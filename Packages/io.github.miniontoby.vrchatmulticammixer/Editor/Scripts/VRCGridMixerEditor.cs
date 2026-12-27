using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(VRCGridMixer))]
public class VRCGridMixerEditor : Editor
{
	private string[] presetOptions = new string[] {
		"Generic Modular Layout",
		"Preview Program and 4x2 layout",
		"Pure 4x4 layout",
		"2x2 plus Preview and 4x2 layout",
		"Program plus 2x2 and 4x2 layout"
	};
	private int selectedPreset = 0;

	public override void OnInspectorGUI()
	{
		DrawDefaultInspector();

		VRCGridMixer mixer = (target as VRCGridMixer);
		CheckAndInitializeArrays(mixer);

		GUILayout.Space(15);
		GUILayout.Label("Multi-View Layout Builder", EditorStyles.boldLabel);

		EditorGUI.BeginChangeCheck();
		selectedPreset = EditorGUILayout.Popup("Layout Presets", selectedPreset, presetOptions);
		if (EditorGUI.EndChangeCheck())
		{
			ApplyPreset(mixer, selectedPreset);
		}

		GUILayout.Space(10);
		GUILayout.Label("Visual Matrix (Click on a cell to assign a source):", EditorStyles.miniLabel);

		int cellSize = 50;
		GUILayout.BeginVertical();
		for (int y = 0; y < 4; y++)
		{
			GUILayout.BeginHorizontal();
			for (int x = 0; x < 4; x++)
			{
				int cellIndex = y * 4 + x;
				int type = mixer.assignedSourceTypes[cellIndex];
				int index = mixer.assignedSourceIndices[cellIndex];

				int spanX = mixer.spanX[cellIndex];
				int spanY = mixer.spanY[cellIndex];

				string buttonText = GetButtonThatApplies(mixer, x, y);

				// 2:1 ratio, comes close enough to 16:9 -> 16:8 -> 2:1
				if (GUILayout.Button(buttonText, GUILayout.Width(cellSize * 2), GUILayout.Height(cellSize)))
				{
					GenericMenu menu = new GenericMenu();
					menu.AddItem(new GUIContent("Empty"), type == -1, () => SetCell(mixer, cellIndex, -1, -1));
					menu.AddSeparator("");
					menu.AddItem(new GUIContent("[PREVIEW]"), type == 1, () => SetCell(mixer, cellIndex, 1, -1));
					menu.AddItem(new GUIContent("[PROGRAM]"), type == 2, () => SetCell(mixer, cellIndex, 2, -1));
					menu.AddSeparator("");

					for (int c = 0; c < 50; c++)
					{
						int camIdx = c;
						menu.AddItem(new GUIContent($"Camera {c + 1:00}"), type == 0 && index == camIdx, () => SetCell(mixer, cellIndex, 0, camIdx));
					}
					if (buttonText.Length > 0) // So no span holders ("Empty" is still fine)
						menu.ShowAsContext();
				}
			}
			GUILayout.EndHorizontal();
		}
		GUILayout.EndVertical();
		GUI.backgroundColor = Color.white;

		GUILayout.Space(10);
		if (GUILayout.Button("Push Global Shader Data", GUILayout.Height(30)))
		{
			EditorUtility.SetDirty(mixer);
			if (!Application.isPlaying)
				UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(mixer.gameObject.scene);
			mixer.UpdateLayoutData();
		}
	}

	private string GetButtonThatApplies(VRCGridMixer mixer, int x, int y)
    {
		if (x >= 4 || y >= 4) return "";

        int cellIndex = y * 4 + x;
        int type = mixer.assignedSourceTypes[cellIndex];
        int index = mixer.assignedSourceIndices[cellIndex];

        int spanX = mixer.spanX[cellIndex];
        int spanY = mixer.spanY[cellIndex];

        for (int yy = 0; yy < Mathf.Min(spanY, 4 - y); yy++)
        {
            for (int xx = 0; xx < Mathf.Min(spanX, 4 - x); xx++)
            {
				if (xx > 0 || yy > 0)
				{
					int indexx = ((y + yy) * 4) + (x + xx);

                    if (yy > 0 && xx > 0)
						mixer.assignedSourceTypes[indexx] = -4;
                    else if (yy > 0)
                        mixer.assignedSourceTypes[indexx] = -3;
                    else
                        mixer.assignedSourceTypes[indexx] = -2;
                }
            }
        }

        string buttonText = "Empty";
        if (type == 0)
        {
            buttonText = $"Cam {index + 1}";
            GUI.backgroundColor = Color.cyan;
        }
        else if (type == 1)
        {
            buttonText = "[PREV]";
            GUI.backgroundColor = new Color(0.2f, 1f, 0.2f); // green
        }
        else if (type == 2)
        {
            buttonText = "[PROG]";
            GUI.backgroundColor = new Color(1f, 0.2f, 0.2f); // red
        }
        else if (type == -2) // <<<<
        {
            buttonText = "";
			if (x > 0) GetButtonThatApplies(mixer, x - 1, y);
        }
        else if (type == -3) // ^^^^
        {
            buttonText = "";
            if (y > 0) GetButtonThatApplies(mixer, x, y - 1);
        }
        else if (type == -4) // <<^^
        {
            buttonText = "";
            if (x > 0 && y > 0) GetButtonThatApplies(mixer, x - 1, y - 1);
        }
        else GUI.backgroundColor = Color.gray;

		return buttonText;
    }

	private void SetCell(VRCGridMixer mixer, int cellIndex, int type, int index)
	{
		Undo.RecordObject(mixer, "Change Grid Source");
		int spanX = mixer.spanX[cellIndex];
		int spanY = mixer.spanY[cellIndex];
		mixer.assignedSourceTypes[cellIndex] = type;
		mixer.assignedSourceIndices[cellIndex] = index;
		mixer.startX[cellIndex] = cellIndex % 4;
		mixer.startY[cellIndex] = cellIndex / 4;
		mixer.spanX[cellIndex] = 1;
		mixer.spanY[cellIndex] = 1;

		for (int y = 0; y < spanY; y++)
		{ 
			for (int x = 0; x < spanX; x++)
			{
				if (x == 0 && y == 0) continue;
				int newIndex = cellIndex + (y * 4) + x;
				mixer.assignedSourceTypes[newIndex] = -1;
				mixer.assignedSourceIndices[newIndex] = -1;
				mixer.spanX[newIndex] = 1;
				mixer.spanY[newIndex] = 1;
			}
		}

		selectedPreset = 0; // custom layout

		EditorUtility.SetDirty(mixer);
		if (Application.isPlaying)
			mixer.UpdateLayoutData(); // Update directly during play mode
		else
			UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(mixer.gameObject.scene);
	}

	private void ApplyPreset(VRCGridMixer mixer, int presetIndex)
	{
		Undo.RecordObject(mixer, "Apply Multi-View Preset");

		mixer.totalColumns = 4;
		mixer.totalRows = 4;

		mixer.assignedSourceTypes = new int[16];
		mixer.assignedSourceIndices = new int[16];
		mixer.startX = new int[16];
		mixer.startY = new int[16];
		mixer.spanX = new int[16];
		mixer.spanY = new int[16];

		for (int i = 0; i < 16; i++)
		{
			mixer.assignedSourceTypes[i] = -1;
			mixer.assignedSourceIndices[i] = -1;
			mixer.startX[i] = i % 4;
			mixer.startY[i] = i / 4;
			mixer.spanX[i] = 1;
			mixer.spanY[i] = 1;
		}

		switch (presetIndex)
		{
			case 1: // Preview, Program and 4x2 layout
				mixer.assignedSourceTypes[0] = 1; mixer.spanX[0] = 2; mixer.spanY[0] = 2;
				mixer.assignedSourceTypes[2] = 2; mixer.startX[2] = 2; mixer.startY[2] = 0; mixer.spanX[2] = 2; mixer.spanY[2] = 2; // [2] cause 8x8 grid

				for (int i = 0; i < 8; i++)
				{
					int idx = 8 + i; // 8 cause 2x4 used up
					mixer.assignedSourceTypes[idx] = 0; mixer.assignedSourceIndices[idx] = i;
				}
				break;

			case 2: // Pure 4x4 layout
				for (int i = 0; i < 16; i++)
				{
					mixer.assignedSourceTypes[i] = 0; mixer.assignedSourceIndices[i] = i;
				}
				break;

			case 3: // 2x2 plus Preview Program and 4x2 layout
				mixer.assignedSourceTypes[0] = 0; mixer.assignedSourceIndices[0] = 0;
				mixer.assignedSourceTypes[1] = 0; mixer.assignedSourceIndices[1] = 1;
				mixer.assignedSourceTypes[4] = 0; mixer.assignedSourceIndices[4] = 2;
				mixer.assignedSourceTypes[5] = 0; mixer.assignedSourceIndices[5] = 3;
				mixer.assignedSourceTypes[2] = 1; mixer.startX[2] = 2; mixer.startY[2] = 0; mixer.spanX[2] = 2; mixer.spanY[2] = 2;
                for (int i = 0; i < 8; i++)
				{
					int idx = 8 + i;
					mixer.assignedSourceTypes[idx] = 0; mixer.assignedSourceIndices[idx] = 4 + i;
				}
				break;

			case 4: // Preview Program plus 2x2 and 4x2 layout
				mixer.assignedSourceTypes[0] = 2; mixer.spanX[0] = 2; mixer.spanY[0] = 2;
                mixer.assignedSourceTypes[2] = 0; mixer.assignedSourceIndices[2] = 0; mixer.startX[2] = 2; mixer.startY[2] = 0;
				mixer.assignedSourceTypes[3] = 0; mixer.assignedSourceIndices[3] = 1; mixer.startX[3] = 3; mixer.startY[3] = 0;
				mixer.assignedSourceTypes[6] = 0; mixer.assignedSourceIndices[6] = 2; mixer.startX[6] = 2; mixer.startY[6] = 1;
				mixer.assignedSourceTypes[7] = 0; mixer.assignedSourceIndices[7] = 3; mixer.startX[7] = 3; mixer.startY[7] = 1;
				for (int i = 0; i < 8; i++)
				{
					int idx = 8 + i;
					mixer.assignedSourceTypes[idx] = 0; mixer.assignedSourceIndices[idx] = 4 + i;
				}
				break;
		}

		EditorUtility.SetDirty(mixer);
		if (Application.isPlaying)
			mixer.UpdateLayoutData(); // Update directly during play mode
		else
			UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(mixer.gameObject.scene);
	}

	private void CheckAndInitializeArrays(VRCGridMixer mixer)
	{
		if (mixer.assignedSourceTypes == null || mixer.assignedSourceTypes.Length != 16)
		{
			mixer.assignedSourceTypes = new int[16];
			mixer.assignedSourceIndices = new int[16];
			mixer.startX = new int[16];
			mixer.startY = new int[16];
			mixer.spanX = new int[16];
			mixer.spanY = new int[16];

			for (int i = 0; i < 16; i++)
			{
				mixer.assignedSourceTypes[i] = -1;
				mixer.assignedSourceIndices[i] = -1;
				mixer.startX[i] = i % 4;
				mixer.startY[i] = i / 4;
				mixer.spanX[i] = 1;
				mixer.spanY[i] = 1;
			}
			EditorUtility.SetDirty(mixer);
			if (Application.isPlaying)
				mixer.UpdateLayoutData(); // Update directly during play mode
			else
				UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(mixer.gameObject.scene);
		}
	}

}
