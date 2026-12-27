using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class VRCGridMixer : UdonSharpBehaviour
{
	[Header("Multi-View Output Target")]
	[HideInInspector] public RenderTexture multiViewOutputRT;
	public Material multiViewMaterial;
	public RenderTexture multiViewInternalBuffer;

	[Header("Studio Inputs")]
	public RenderTexture programTexture;
	public RenderTexture previewTexture;
	public CameraComponent[] allWorldCameras;

	[SerializeField] private RenderTexture[] generatedCameraPool = new RenderTexture[16];

	[HideInInspector] public int[] assignedSourceTypes;
	[HideInInspector] public int[] assignedSourceIndices;
	[HideInInspector] public int[] startX;
	[HideInInspector] public int[] startY;
	[HideInInspector] public int[] spanX;
	[HideInInspector] public int[] spanY;

	[HideInInspector] public int totalColumns = 4;
	[HideInInspector] public int totalRows = 4;
	[HideInInspector] public bool IsMultiViewActive { get; private set; } = false;

	void Start()
	{
		UpdateLayoutData();
	}

	public void SetMultiViewActive(bool active)
	{
		IsMultiViewActive = active;

		if (active)
		{
			ActivateMultiViewCameras();
			UpdateLayoutData();
		}
		else
		{
			DeactivateMultiViewCameras();
		}
	}

	private void ActivateMultiViewCameras()
	{
		if (allWorldCameras == null) return;

		// Loop door al je grid slots (max 16)
		for (int i = 0; i < 16; i++)
		{
			// Is dit slot een camera-vakje?
			if (assignedSourceTypes[i] == 0)
			{
				int camIdx = assignedSourceIndices[i];

				// Controleer of de camera bestaat
				if (camIdx >= 0 && camIdx < allWorldCameras.Length && allWorldCameras[camIdx] != null)
				{
					CameraComponent camComp = allWorldCameras[camIdx];

					if (generatedCameraPool != null && generatedCameraPool.Length >= camIdx && generatedCameraPool[camIdx] != null)
					{
						RenderTexture uniqueRT = generatedCameraPool[camIdx];
						// Maybe force resolution?
						//uniqueRT.width = 480; // 1920 / 4;
						//uniqueRT.height = 270; // 1080 / 4;

						// Koppel de camera LIVE los van de shared texture en geef hem zijn eigen RT
						camComp.previewCamera.targetTexture = uniqueRT;
						camComp.previewCamera.gameObject.SetActive(true);

						// Geef deze unieke texture direct door aan de shader
						if (multiViewMaterial != null)
						{
							multiViewMaterial.SetTexture($"_CamTex{camIdx}", uniqueRT);
						}
					}
				}
			}
		}
	}

	private void DeactivateMultiViewCameras()
	{
		if (allWorldCameras == null) return;

		for (int c = 0; c < allWorldCameras.Length; c++)
		{
			if (allWorldCameras[c] != null)
			{
				// perhaps check if the camera is still actively used, as in held down by the operator. But likely the operator won't be watching the multiview anyways.
				allWorldCameras[c].previewCamera.targetTexture = null;
				allWorldCameras[c].previewCamera.gameObject.SetActive(false);
			}
		}
	}

	public void UpdateLayoutData()
	{
		if (multiViewMaterial == null || assignedSourceTypes == null) return;

		int activeSlotsCount = 0;

		for (int i = 0; i < 16; i++)
		{
			if (assignedSourceTypes[i] != -1 && activeSlotsCount < 16)
			{
				float x = (float)startX[i] / totalColumns;
				float y = 1.0f - ((float)startY[i] / totalRows) - ((float)spanY[i] / totalRows);
				float width = (float)spanX[i] / totalColumns;
				float height = (float)spanY[i] / totalRows;
				Vector4 rect = new Vector4(x, y, width, height);

				multiViewMaterial.SetVector($"_GridRect{activeSlotsCount}", rect);
				multiViewMaterial.SetVector($"_GridMeta{activeSlotsCount}", new Vector4(assignedSourceTypes[i], assignedSourceIndices[i], 0, 0));

				if (generatedCameraPool != null && generatedCameraPool.Length >= activeSlotsCount && generatedCameraPool[activeSlotsCount] != null)
				{
					RenderTexture uniqueRT = generatedCameraPool[activeSlotsCount];
					multiViewMaterial.SetTexture($"_CamTex{activeSlotsCount}", uniqueRT);
				}
				activeSlotsCount++;
			}
		}

		// Reset unused slots
		for (int i = activeSlotsCount; i < 16; i++)
		{
			multiViewMaterial.SetVector($"_GridRect{i}", new Vector4(-1, -1, -1, -1));
			multiViewMaterial.SetVector($"_GridMeta{i}", new Vector4(-1, -1, 0, 0));
			multiViewMaterial.SetTexture($"_CamTex{i}", null);
		}
	}

	void LateUpdate()
	{
		if (IsMultiViewActive && multiViewMaterial != null && multiViewOutputRT != null && multiViewInternalBuffer != null)
		{
			if (programTexture != null) multiViewMaterial.SetTexture("_ProgramTex", programTexture);
			//if (previewTexture != null) multiViewMaterial.SetTexture("_PreviewTex", previewTexture);

			VRCGraphics.Blit(null, multiViewInternalBuffer, multiViewMaterial);
			VRCGraphics.Blit(multiViewInternalBuffer, multiViewOutputRT);
		}
	}
}