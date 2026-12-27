using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class CableController : UdonSharpBehaviour
{
	[Header("References")]
	[Tooltip("The pickup component from this object")]
	[SerializeField] private VRC_Pickup pickupHandTarget;

	[Tooltip("The transform that will be rotated to point at the pickup. This is usually the camera pivot on the tripod")]
	[SerializeField] private Transform cameraPivot;

	[Tooltip("The cameraComponent to update with OnPickup and OnDrop. Will get autodetected if not specified")]
	[SerializeField] private CameraComponent cameraComponent = null;

	[SerializeField] private LineRenderer cable1;
	[SerializeField] private LineRenderer cable2;
	[SerializeField] private LineRenderer cable3;
	[SerializeField] private LineRenderer cable4;

	[SerializeField] private Transform hookCable1;
	[SerializeField] private Transform hookCable2;
	[SerializeField] private Transform hookCable3;
	[SerializeField] private Transform hookCable4;

	private void SetOwnerIfNotOwnerYet(GameObject gameObject)
	{
		if (NetworkCalling.InNetworkCall) return;

		if (!Networking.IsOwner(gameObject))
		{
			Networking.SetOwner(Networking.LocalPlayer, gameObject);
		}
	}

	void Start()
	{
		if (NetworkCalling.InNetworkCall) return;

		cable1.SetPosition(0, hookCable1.localPosition);
		cable1.SetPosition(1, cameraPivot.localPosition);
		cable2.SetPosition(0, hookCable2.localPosition);
		cable2.SetPosition(1, cameraPivot.localPosition);
		cable3.SetPosition(0, hookCable3.localPosition);
		cable3.SetPosition(1, cameraPivot.localPosition);
		cable4.SetPosition(0, hookCable4.localPosition);
		cable4.SetPosition(1, cameraPivot.localPosition);
	}

	void LateUpdate()
	{
		cable1.SetPosition(1, cameraPivot.localPosition);
		cable2.SetPosition(1, cameraPivot.localPosition);
		cable3.SetPosition(1, cameraPivot.localPosition);
		cable4.SetPosition(1, cameraPivot.localPosition);
	}

	public override void OnPickup()
	{
		if (NetworkCalling.InNetworkCall) return;

		SetOwnerIfNotOwnerYet(gameObject);
		cameraComponent.OnPickup();
	}

	public override void OnDrop()
	{
		if (NetworkCalling.InNetworkCall) return;

		cameraComponent.OnDrop();
	}
}
