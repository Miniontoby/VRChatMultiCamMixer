using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class TallyLightComponent : UdonSharpBehaviour
{
	[Tooltip("Should get autodetected")]
	private MeshRenderer meshRenderer = null;

	void Start()
	{
		if (NetworkCalling.InNetworkCall) return;

		meshRenderer = GetComponentInChildren<MeshRenderer>();
		if (meshRenderer == null)
			Debug.LogWarningFormat("[TallyLightComponent] '{0}' could not find its meshRenderer!", gameObject.name);
		else if (meshRenderer.material == null)
			Debug.LogWarningFormat("[TallyLightComponent] '{0}' could not find its meshRenderer.material!", gameObject.name);
	}

	public Color Color
	{
		set
		{
			if (NetworkCalling.InNetworkCall) return;

			if (meshRenderer != null && meshRenderer.material != null)
				meshRenderer.material.color = value;
		}
	}
}
