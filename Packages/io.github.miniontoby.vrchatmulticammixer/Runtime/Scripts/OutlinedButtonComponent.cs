using TMPro;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDK3.UdonNetworkCalling;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class OutlinedButtonComponent : UdonSharpBehaviour
{
	[Tooltip("Will autodetect if not specified")]
	[SerializeField] private Image outline = null;

	[Tooltip("Will autodetect if not specified")]
	[SerializeField] private TextMeshProUGUI text = null;

	void Start()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (outline == null)
			outline = GetComponentInChildren<Image>();
		if (text == null)
			text = GetComponentInChildren<TextMeshProUGUI>();
	}

	public void SetColor(Color color)
	{
		if (NetworkCalling.InNetworkCall) return;

		if (text != null && outline != null)
			text.color = outline.color = color;
	}
}
