using Cinemachine;
using System;
using System.Xml;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.Continuous)] // Continuous so we can put a VRCPickup onto it as well.
public class CameraComponent : UdonSharpBehaviour
{
	[Tooltip("Assign a pickup for it to get its interact and use text automatically get updated to say the number of the camera input. Autodetected if not supplied")]
	public VRCPickup pickup = null;
	public CinemachineVirtualCamera virtualCamera = null;
	public Camera previewCamera = null;
	public ScreenComponent previewScreen = null;
	public TallyLightComponent tallyLight = null;
    [NonSerialized] public VRCGridMixer internalGridMixer = null;

    [UdonSynced] private float zoomSynced = 60;

	[NonSerialized] private string inputField = string.Empty;
#if PLATFORM_STANDALONE
	[NonSerialized] private bool onPC = true;
#else
	[NonSerialized] private bool onPC = false;
#endif

	void Start()
	{
		if (NetworkCalling.InNetworkCall) return;

		bool inVR = Networking.LocalPlayer.IsUserInVR();
		bool onMobile = !onPC && !inVR;
		inputField = onMobile ? string.Empty : (inVR ? "Vertical" : "Mouse ScrollWheel");

		if (pickup == null)
			pickup = GetComponentInChildren<VRCPickup>();
		if (virtualCamera == null)
			virtualCamera = GetComponentInChildren<CinemachineVirtualCamera>();
		if (previewCamera == null)
			previewCamera = GetComponentInChildren<Camera>();
		if (previewScreen == null)
			previewScreen = GetComponentInChildren<ScreenComponent>();
		if (tallyLight == null)
			tallyLight = GetComponentInChildren<TallyLightComponent>();
	}

	void Update()
	{
		if (previewCamera != null && !string.IsNullOrEmpty(inputField))
		{
			if (Networking.IsOwner(gameObject))
			{
				if (previewCamera.gameObject.activeSelf)
				{
					float mouseScrollWheel = Input.GetAxis(inputField);
					float zoomValue = zoomSynced + -mouseScrollWheel * 10; // up is negative, down is positive
					if (zoomValue < 1) zoomValue = 1;
					if (zoomValue > 90) zoomValue = 90; //179 is total max
					previewCamera.fieldOfView = zoomValue;

					zoomSynced = zoomValue;
					RequestSerialization();
				}
			}
			else
			{
				previewCamera.fieldOfView = zoomSynced;
			}
		}
	}

	public override void OnPickup()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (previewCamera != null)
		{
			previewCamera.gameObject.SetActive(true);
			if (previewScreen != null && previewScreen.renderTexture != null)
            {
                previewScreen.gameObject.SetActive(true);
                previewCamera.targetTexture = previewScreen.renderTexture;
				/*
                if (internalGridMixer != null && internalGridMixer.IsMultiViewActive)
                {
					previewScreen.renderTexture = previewCamera.targetTexture;
                }
				*/
            }
		}
	}

	public override void OnDrop()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (previewScreen != null)
		{
			previewScreen.gameObject.SetActive(false);
		}
		if (previewCamera != null)
		{
			if (internalGridMixer != null && internalGridMixer.IsMultiViewActive)
			{
				internalGridMixer.SetMultiViewActive(true);
                // just to call ActivateMultiViewCameras()
            }
            else
			{
				previewCamera.gameObject.SetActive(false);
				previewCamera.targetTexture = null;
			}
		}
	}

	public float GetZoomValue()
	{
		return zoomSynced;
	}
}
