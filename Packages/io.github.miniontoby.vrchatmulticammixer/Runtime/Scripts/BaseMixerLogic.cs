using Cinemachine;
using System;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;

/// <summary>
/// The Base for any mixer. Contains the shared methods for all mixers.
/// </summary>
[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class BaseMixerLogic : UdonSharpBehaviour
{
	[Header("Inputs")]
	[SerializeField] protected CameraComponent[] inputs;

	[Header("Internal")]
	[Tooltip("Render texture used for Program feed")]
	[SerializeField] protected RenderTexture internalProgramRenderTexture;
	[Tooltip("Render texture used for output on the screen")]
	[SerializeField] protected RenderTexture internalOutputRenderTexture;
	[SerializeField] protected RenderTexture internalFallbackRenderTexture;
	[SerializeField] protected Camera internalProgramCamera;
	[SerializeField] protected VRCGridMixer internalGridMixer;

	[SerializeField] protected Button internalTransitionCutButton;
	[SerializeField] protected Button internalTransitionAutoButton;
	[SerializeField] protected Button internalTransitionFTBButton;

	[SerializeField] protected OutlinedButtonComponent internalOutputCleanButton;
	[SerializeField] protected OutlinedButtonComponent internalOutputPVRButton;
	[SerializeField] protected OutlinedButtonComponent internalOutputMVButton;
	[SerializeField] protected OutlinedButtonComponent internalOutputPGMButton;

	protected Component[] eventObjects = new Component[0];
	protected string[] eventProgramCallbacks = new string[0];
	protected string[] eventPreviewCallbacks = new string[0];

	[UdonSynced, FieldChangeCallback(nameof(CurrentProgramByte))]
	protected byte _currentProgram = (byte)MixerStateEnum.InputBlack;

	protected byte CurrentProgramByte
	{
		set
		{
			Button newProgramInput = GetButton(value);
			if (newProgramInput != null)
			{
				CinemachineVirtualCamera newProgramCamera = GetVirtualCamera(value);
				if (newProgramCamera != null)
				{
					Button currentProgramInput = GetButton(_currentProgram);
					if (currentProgramInput != null)
					{
						CinemachineVirtualCamera currentProgramCamera = GetVirtualCamera(_currentProgram);
						if (currentProgramCamera != null)
						{
							currentProgramCamera.gameObject.SetActive(false);
							currentProgramInput.image.color = _currentPreview != _currentProgram ? Color.white : Color.green;
							SetTallyColor(_currentProgram, currentProgramInput.image.color);
						}
						else if (_currentProgram <= (byte)MixerStateEnum.Input8)
						{
							currentProgramInput.image.color = Color.gray;
							SetTallyColor(_currentProgram, currentProgramInput.image.color);
						}
					}

					_currentProgram = value;
					newProgramCamera.gameObject.SetActive(true);
					newProgramInput.image.color = Color.red;
					SetTallyColor(value, newProgramInput.image.color);
					ProcessProgramEvents();
				}
			}
		}
		get => _currentProgram;
	}

	public MixerStateEnum CurrentProgram
	{
		set => CurrentProgramByte = (byte)value;
		get => (MixerStateEnum)CurrentProgramByte;
	}

	[UdonSynced, FieldChangeCallback(nameof(CurrentPreviewByte))]
	protected byte _currentPreview = (byte)MixerStateEnum.InputBlack;

	protected byte CurrentPreviewByte
	{
		set
		{
			Button newPreviewInput = GetButton(value);
			if (newPreviewInput != null)
			{
				if (GetVirtualCamera(value) != null)
				{
					Button currentPreviewInput = GetButton(_currentPreview);
					if (currentPreviewInput != null)
					{
						if (_currentPreview != _currentProgram)
						{
							currentPreviewInput.image.color = GetVirtualCamera(_currentPreview) != null ? Color.white : Color.gray;
							SetTallyColor(_currentPreview, currentPreviewInput.image.color);
						}
						// else it should stay red
					}


					_currentPreview = value;
					if (_currentPreview != _currentProgram)
					{
						newPreviewInput.image.color = Color.green;
						SetTallyColor(value, newPreviewInput.image.color);
					}
					// else it should stay red

					internalTransitionAutoButton.enabled = internalTransitionCutButton.enabled = _currentPreview != _currentProgram;
					internalTransitionAutoButton.image.color = internalTransitionCutButton.image.color = _currentPreview != _currentProgram ? Color.white : Color.gray;
					ProcessPreviewEvents();
				}
			}
			else if (value == (byte)MixerStateEnum.None)
			{
				Button currentPreviewInput = GetButton(_currentPreview);
				if (currentPreviewInput != null)
				{
					if (_currentPreview != _currentProgram)
					{
						currentPreviewInput.image.color = GetVirtualCamera(_currentPreview) != null ? Color.white : Color.gray;
						SetTallyColor(_currentPreview, currentPreviewInput.image.color);
					}
					// else it should stay red
				}

				_currentPreview = value;
				ProcessPreviewEvents();
			}
		}
		get => _currentPreview;
	}

	public MixerStateEnum CurrentPreview
	{
		set => CurrentPreviewByte = (byte)value;
		get => (MixerStateEnum)CurrentPreviewByte;
	}

	// This is a local setting
	protected MixerStateEnum _currentDisplayed;
	public MixerStateEnum CurrentDisplayed
	{
		set
		{
			OutlinedButtonComponent currentButton = GetButton(_currentDisplayed, true);
			if (currentButton != null)
			{
				currentButton.SetColor(Color.gray);
				CameraComponent currentCameraComponent = GetCameraComponent(_currentDisplayed);
				if (currentCameraComponent != null && currentCameraComponent.virtualCamera != null)
				{
					if (!internalGridMixer.IsMultiViewActive)
					{
						currentCameraComponent.previewCamera.gameObject.SetActive(false);
						currentCameraComponent.previewCamera.targetTexture = null;
					}
				}
				else if (_currentDisplayed == MixerStateEnum.OutputClean)
				{
					// TODO
				}
				else if (_currentDisplayed == MixerStateEnum.OutputPVR)
				{
					// TODO
				}
				else if (_currentDisplayed == MixerStateEnum.OutputMV)
				{
					// TODO
					if (internalGridMixer != null) internalGridMixer.SetMultiViewActive(false);
				}
				else if (_currentDisplayed == MixerStateEnum.OutputPGM)
				{
					internalProgramCamera.targetTexture = internalProgramRenderTexture;
				}
			}

			OutlinedButtonComponent newButton = GetButton(value, true);
			if (newButton != null)
			{
				CameraComponent cameraComponent = GetCameraComponent(value);
				if (cameraComponent != null && cameraComponent.virtualCamera != null)
				{
					cameraComponent.previewCamera.targetTexture = internalOutputRenderTexture;
					cameraComponent.previewCamera.gameObject.SetActive(true);
				}
				else if (value == MixerStateEnum.OutputClean)
				{
					// TODO
				}
				else if (value == MixerStateEnum.OutputPVR)
				{
					// TODO
				}
				else if (value == MixerStateEnum.OutputMV)
				{
					if (internalGridMixer != null)
					{
						internalGridMixer.multiViewOutputRT = internalOutputRenderTexture;
						internalGridMixer.allWorldCameras = inputs;

						internalGridMixer.programTexture = internalProgramRenderTexture;
						//internalGridMixer.previewTexture = internalPreviewRenderTexture;

						internalGridMixer.SetMultiViewActive(true); 
					} 
				}
				else if (value == MixerStateEnum.OutputPGM)
				{
					internalProgramCamera.targetTexture = internalOutputRenderTexture;
				}
				else
				{
					return;
				}
				newButton.SetColor(Color.white);
			}
			_currentDisplayed = value;
		}
		get => _currentDisplayed;
	}

	protected void InitializeInput(byte currentIndex)
	{
		if (NetworkCalling.InNetworkCall) return;

		MixerStateEnum currentIndexEnum = (MixerStateEnum)currentIndex;

		CameraComponent inputComponent = GetCameraComponent(currentIndexEnum);
		bool hasVirtualCamera = (inputComponent != null && inputComponent.virtualCamera != null) || currentIndex >= (byte)MixerStateEnum.InputMP1;

		Button inputButton = GetButton(currentIndexEnum);
		if (inputButton != null)
		{
			inputButton.enabled = hasVirtualCamera;
			inputButton.image.color = hasVirtualCamera ? Color.white : Color.gray;
		}

		OutlinedButtonComponent outputButton = GetButton(currentIndexEnum, true);
		if (outputButton != null)
		{
			outputButton.SetColor(hasVirtualCamera ? Color.gray : Color.black);
		}

		if (inputComponent != null)
		{
			if (inputComponent.pickup != null)
			{
				// When a pickup is attached, set its interact and use texts to say which camera it is
				string cameraId = currentIndex.ToString().Replace("Input", "");
				inputComponent.pickup.UseText = "You are operating Camera " + cameraId;
				inputComponent.pickup.InteractionText = "Operate Camera " + cameraId;
			}
			if (inputComponent.previewScreen != null)
			{
				// Make sure to hide any preview screen on startup, in case I forgot to hide them whilst testing ;)
				inputComponent.previewScreen.gameObject.SetActive(false);
			}
			if (inputComponent.tallyLight != null)
			{
				// Make sure to reset all tally lights to default state on startup, in case I forgot to hide them whilst testing ;)
				inputComponent.tallyLight.Color = hasVirtualCamera ? Color.white : Color.gray;
			}
			inputComponent.internalGridMixer = internalGridMixer;
		}
	}

	void Start()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (internalGridMixer != null)
		{
			internalGridMixer.allWorldCameras = inputs;
		}

		// Unsure if for loops are the best way to do stuff in udon sharp...
		for (byte currentIndex = (byte)MixerStateEnum.Input1; currentIndex <= (byte)MixerStateEnum.OutputPGM; currentIndex++)
		{
			InitializeInput(currentIndex);
		}

		CurrentDisplayed = MixerStateEnum.OutputPGM;
	}

	public void _RegisterEvent(Component obj, string programCallback, string previewCallback)
	{
		if (NetworkCalling.InNetworkCall) return;

		eventObjects = Add(eventObjects, obj);
		eventProgramCallbacks = Add(eventProgramCallbacks, programCallback);
		eventPreviewCallbacks = Add(eventPreviewCallbacks, previewCallback);
	}

	void ProcessProgramEvents()
	{
		if (NetworkCalling.InNetworkCall) return;

		for (int i = 0; i < eventObjects.Length; i++)
		{
			if (!eventObjects[i]) continue;
			UdonSharpBehaviour behaviour = (UdonSharpBehaviour)eventObjects[i];
			if (Utilities.IsValid(behaviour))
				behaviour.SendCustomEvent(eventProgramCallbacks[i]);
		}
	}

	void ProcessPreviewEvents()
	{
		if (NetworkCalling.InNetworkCall) return;

		for (int i = 0; i < eventObjects.Length; i++)
		{
			if (!eventObjects[i]) continue;
			UdonSharpBehaviour behaviour = (UdonSharpBehaviour)eventObjects[i];
			if (Utilities.IsValid(behaviour))
				behaviour.SendCustomEvent(eventPreviewCallbacks[i]);
		}
	}


	#region Custom Event Listeners
	public void OnButtonInputMP1Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		//if (inputMP1 != null)
		//{
		CurrentPreview = MixerStateEnum.InputMP1;
		Networking.SetOwner(Networking.LocalPlayer, gameObject);
		RequestSerialization();
		//}
	}

	public void OnButtonInputMP2Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		//if (inputMP2 != null)
		//{
		CurrentPreview = MixerStateEnum.InputMP2;
		Networking.SetOwner(Networking.LocalPlayer, gameObject);
		RequestSerialization();
		//}
	}

	public void OnButtonInputSRCClicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		//if (inputSRC != null)
		//{
		//CurrentPreview = MixerStateEnum.InputSRC;
		//Networking.SetOwner(Networking.LocalPlayer, gameObject);
		//RequestSerialization();
		//}
	}

	public void OnButtonInputBlackClicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		//if (inputBlack != null)
		//{
		CurrentPreview = MixerStateEnum.InputBlack;
		Networking.SetOwner(Networking.LocalPlayer, gameObject);
		RequestSerialization();
		//}
	}

	public void OnButtonOutputCleanClicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		CurrentDisplayed = MixerStateEnum.OutputClean;
	}

	public void OnButtonOutputPVRClicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		CurrentDisplayed = MixerStateEnum.OutputPVR;
	}

	public void OnButtonOutputMVClicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		CurrentDisplayed = MixerStateEnum.OutputMV;
	}

	public void OnButtonOutputPGMClicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		CurrentDisplayed = MixerStateEnum.OutputPGM;
	}

	public void OnButtonTransitionCutClicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		MixerStateEnum oldProgram = CurrentProgram;
		MixerStateEnum oldPreview = CurrentPreview;
		CurrentPreview = MixerStateEnum.None;
		CurrentProgram = oldPreview;
		CurrentPreview = oldProgram;
		Networking.SetOwner(Networking.LocalPlayer, gameObject);
		RequestSerialization();
	}

	public void OnButtonTransitionAutoClicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		MixerStateEnum oldProgram = CurrentProgram;
		MixerStateEnum oldPreview = CurrentPreview;
		CurrentPreview = MixerStateEnum.None;
		CurrentProgram = oldPreview;
		CurrentPreview = oldProgram;
		// @TODO make this auto, instead of cut
		Networking.SetOwner(Networking.LocalPlayer, gameObject);
		RequestSerialization();
	}
	#endregion


	#region Utilities
	protected virtual CameraComponent GetCameraComponent(MixerStateEnum input)
	{
		return null;
	}

	protected virtual CinemachineVirtualCamera GetVirtualCamera(MixerStateEnum input)
	{
		CameraComponent cameraComponent = GetCameraComponent(input);
		if (cameraComponent != null)
			return cameraComponent.virtualCamera;
		return null;
	}

	protected virtual CinemachineVirtualCamera GetVirtualCamera(byte input)
	{
		return GetVirtualCamera((MixerStateEnum)input);
	}

	protected virtual void SetTallyColor(byte input, Color color)
	{
		if (NetworkCalling.InNetworkCall) return;

		CameraComponent cameraComponent = GetCameraComponent((MixerStateEnum)input);
		if (cameraComponent != null)
			cameraComponent.tallyLight.Color = color;
	}

	protected virtual OutlinedButtonComponent GetButton(MixerStateEnum input, bool wantsOutput)
	{
		if (!wantsOutput) return null;

		if (input == MixerStateEnum.OutputClean) return internalOutputCleanButton;
		else if (input == MixerStateEnum.OutputPVR) return internalOutputPVRButton;
		else if (input == MixerStateEnum.OutputMV) return internalOutputMVButton;
		else if (input == MixerStateEnum.OutputPGM) return internalOutputPGMButton;
		return null;
	}

	protected virtual Button GetButton(MixerStateEnum input)
	{
		return null;
	}

	protected virtual Button GetButton(byte input)
	{
		return GetButton((MixerStateEnum)input);
	}

	private string[] Add(string[] inputArray, string toAdd)
	{
		string[] output = new string[inputArray.Length + 1];
		Array.Copy(inputArray, output, inputArray.Length);
		output[inputArray.Length] = toAdd;
		return output;
	}

	private Component[] Add(Component[] inputArray, Component toAdd)
	{
		Component[] output = new Component[inputArray.Length + 1];
		Array.Copy(inputArray, output, inputArray.Length);
		output[inputArray.Length] = toAdd;
		return output;
	}
	#endregion
}
