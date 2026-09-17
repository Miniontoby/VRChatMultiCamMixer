using Cinemachine;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class DollyController : UdonSharpBehaviour
{
	[Header("References")]
	[Tooltip("The pickup component from this object")]
	[SerializeField] private VRC_Pickup pickupHandTarget;
	
	[Tooltip("The transform that will be rotated to point at the pickup. This is usually the camera pivot on the tripod")]
	[SerializeField] private Transform cameraPivot;

	[Tooltip("The dolly cart that will be moved to point at the pickup.")]
	[SerializeField] private CinemachineDollyCart dollyCart;

	[Tooltip("The transform that will be rotated")]
	[SerializeField] private Transform gripResetPoint;

	[Tooltip("The cameraComponent to update with OnPickup and OnDrop. Will get autodetected if not specified")]
	[SerializeField] private CameraComponent cameraComponent = null;

	[Header("Settings")]
	[Tooltip("Smoothing factor for syncing to prevent jitter")]
	[SerializeField] private float lerpSpeed = 15f;

	[Tooltip("Rotation offset if needed")]
	[SerializeField] private Vector3 rotationOffsetEuler = new Vector3(0, -90, 0); //90 by default because it's sideways otherwise


	//Networked Rotation
	[UdonSynced] private Quaternion syncedRotation;
	[UdonSynced] private float syncedDistance = 0;
	private float localDistance = 0;

	private bool isHeld = false;
	private Rigidbody pickupRigidbody;
	private Quaternion rotationCorrection;
	private float currentVelocity = 0;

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

		if (cameraComponent == null) cameraComponent = GetComponentInChildren<CameraComponent>();

		if (cameraPivot == null) cameraPivot = transform;
		syncedRotation = cameraPivot.rotation;
		syncedDistance = 0;

		if (pickupHandTarget != null)
		{
			pickupRigidbody = pickupHandTarget.GetComponent<Rigidbody>();
		}

		rotationCorrection = Quaternion.Euler(rotationOffsetEuler);
	}

	void LateUpdate()
	{
		//float smoothFactor = 1f - Mathf.Exp(-lerpSpeed * Time.deltaTime);
		float smoothTime = 0.05f;
		if (Networking.IsOwner(gameObject))
		{
			if (isHeld && pickupHandTarget != null)
			{
				Vector3 targetDirection = pickupHandTarget.transform.position - cameraPivot.position;

				if (targetDirection != Vector3.zero)
				{
					Quaternion rawLookRotation = Quaternion.LookRotation(targetDirection);

					Quaternion targetRotation = rawLookRotation * rotationCorrection;

					localDistance = dollyCart.m_Path.FindClosestPoint(pickupHandTarget.transform.position, (int)dollyCart.m_Position, 0, 100);

					cameraPivot.rotation = Quaternion.Slerp(cameraPivot.rotation, targetRotation, lerpSpeed * Time.deltaTime);
					dollyCart.m_Position = Mathf.SmoothDamp(dollyCart.m_Position, localDistance, ref currentVelocity, smoothTime);

					syncedRotation = targetRotation;
					syncedDistance = localDistance;
					RequestSerialization();
				}
				else if (dollyCart.m_Position != localDistance)
				{
					dollyCart.m_Position = Mathf.SmoothDamp(dollyCart.m_Position, localDistance, ref currentVelocity, smoothTime);
				}
			}
			else if (!isHeld && gripResetPoint != null && pickupHandTarget != null)
			{
				pickupHandTarget.transform.SetPositionAndRotation(gripResetPoint.position, gripResetPoint.rotation);
			}
		}
		else
		{
			if (!isHeld && gripResetPoint != null && pickupHandTarget != null)
			{
				pickupHandTarget.transform.SetPositionAndRotation(gripResetPoint.position, gripResetPoint.rotation);
			}
		}

		if (cameraPivot.rotation != syncedRotation)
			cameraPivot.rotation = Quaternion.Slerp(cameraPivot.rotation, syncedRotation, lerpSpeed * Time.deltaTime);
		if (dollyCart.m_Position != localDistance)
			dollyCart.m_Position = Mathf.SmoothDamp(dollyCart.m_Position, localDistance, ref currentVelocity, smoothTime);
	}

	public override void OnPickup()
	{
		if (NetworkCalling.InNetworkCall) return;

		SetOwnerIfNotOwnerYet(gameObject);
		cameraComponent.OnPickup();
		isHeld = true;
	}

	public override void OnDrop()
	{
		if (NetworkCalling.InNetworkCall) return;

		isHeld = false;
		cameraComponent.OnDrop();

		if (pickupHandTarget != null && gripResetPoint != null)
		{
			SetOwnerIfNotOwnerYet(pickupHandTarget.gameObject);
			pickupHandTarget.transform.SetPositionAndRotation(gripResetPoint.position, gripResetPoint.rotation);

			if (pickupRigidbody != null)
			{
				pickupRigidbody.velocity = Vector3.zero;
				pickupRigidbody.angularVelocity = Vector3.zero;
			}
		}
	}

}