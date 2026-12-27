using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class MixerLogicScript : BaseMixerLogic
{
	[Header("Internal")]
    [SerializeField] protected Button internalInput1Button;
	[SerializeField] protected Button internalInput2Button;
	[SerializeField] protected Button internalInput3Button;
	[SerializeField] protected Button internalInput4Button;
	[SerializeField] protected Button internalInput5Button;
	[SerializeField] protected Button internalInput6Button;
	[SerializeField] protected Button internalInput7Button;
	[SerializeField] protected Button internalInput8Button;
	[SerializeField] protected Button internalInputMP1Button;
	[SerializeField] protected Button internalInputMP2Button;
	[SerializeField] protected Button internalInputSRCButton; // Not really used yet, but sure
	[SerializeField] protected Button internalInputBlackButton;

	[SerializeField] protected OutlinedButtonComponent internalOutput1Button;
	[SerializeField] protected OutlinedButtonComponent internalOutput2Button;
	[SerializeField] protected OutlinedButtonComponent internalOutput3Button;
	[SerializeField] protected OutlinedButtonComponent internalOutput4Button;
	[SerializeField] protected OutlinedButtonComponent internalOutput5Button;
	[SerializeField] protected OutlinedButtonComponent internalOutput6Button;
	[SerializeField] protected OutlinedButtonComponent internalOutput7Button;
	[SerializeField] protected OutlinedButtonComponent internalOutput8Button;

    #region Custom Event Listeners
    public void OnButtonInput1Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 1 && inputs[0] != null)
		{
			Networking.SetOwner(Networking.LocalPlayer, gameObject);
			CurrentPreview = MixerStateEnum.Input1;
			RequestSerialization();
		}
	}

	public void OnButtonInput2Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 2 && inputs[1] != null)
		{
			Networking.SetOwner(Networking.LocalPlayer, gameObject);
			CurrentPreview = MixerStateEnum.Input2;
			RequestSerialization();
		}
	}

	public void OnButtonInput3Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 3 && inputs[2] != null)
		{
			Networking.SetOwner(Networking.LocalPlayer, gameObject);
			CurrentPreview = MixerStateEnum.Input3;
			RequestSerialization();
		}
	}

	public void OnButtonInput4Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 4 && inputs[3] != null)
		{
			Networking.SetOwner(Networking.LocalPlayer, gameObject);
			CurrentPreview = MixerStateEnum.Input4;
			RequestSerialization();
		}
	}

	public void OnButtonInput5Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 5 && inputs[4] != null)
		{
			Networking.SetOwner(Networking.LocalPlayer, gameObject);
			CurrentPreview = MixerStateEnum.Input5;
			RequestSerialization();
		}
	}

	public void OnButtonInput6Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 6 && inputs[5] != null)
		{
			Networking.SetOwner(Networking.LocalPlayer, gameObject);
			CurrentPreview = MixerStateEnum.Input6;
			RequestSerialization();
		}
	}

	public void OnButtonInput7Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 7 && inputs[6] != null)
		{
			Networking.SetOwner(Networking.LocalPlayer, gameObject);
			CurrentPreview = MixerStateEnum.Input7;
			RequestSerialization();
		}
	}

	public void OnButtonInput8Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 8 && inputs[7] != null)
		{
			Networking.SetOwner(Networking.LocalPlayer, gameObject);
			CurrentPreview = MixerStateEnum.Input8;
			RequestSerialization();
		}
	}


	public void OnButtonOutput1Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 1 && inputs[0] != null)
		{
			CurrentDisplayed = MixerStateEnum.Input1;
		}
	}

	public void OnButtonOutput2Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 2 && inputs[1] != null)
		{
			CurrentDisplayed = MixerStateEnum.Input2;
		}
	}

	public void OnButtonOutput3Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 3 && inputs[2] != null)
		{
			CurrentDisplayed = MixerStateEnum.Input3;
		}
	}

	public void OnButtonOutput4Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 4 && inputs[3] != null)
		{
			CurrentDisplayed = MixerStateEnum.Input4;
		}
	}

	public void OnButtonOutput5Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 5 && inputs[4] != null)
		{
			CurrentDisplayed = MixerStateEnum.Input5;
		}
	}

	public void OnButtonOutput6Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 6 && inputs[5] != null)
		{
			CurrentDisplayed = MixerStateEnum.Input6;
		}
	}

	public void OnButtonOutput7Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 7 && inputs[6] != null)
		{
			CurrentDisplayed = MixerStateEnum.Input7;
		}
	}

	public void OnButtonOutput8Clicked()
	{
		if (NetworkCalling.InNetworkCall) return;

		if (inputs.Length >= 8 && inputs[7] != null)
		{
			CurrentDisplayed = MixerStateEnum.Input8;
		}
	}
    #endregion


    #region Utilities
    protected override CameraComponent GetCameraComponent(MixerStateEnum input)
	{
		if (input == MixerStateEnum.Input1 && inputs.Length >= 1) return inputs[0];
		else if (input == MixerStateEnum.Input2 && inputs.Length >= 2) return inputs[1];
		else if (input == MixerStateEnum.Input3 && inputs.Length >= 3) return inputs[2];
		else if (input == MixerStateEnum.Input4 && inputs.Length >= 4) return inputs[3];
		else if (input == MixerStateEnum.Input5 && inputs.Length >= 5) return inputs[4];
		else if (input == MixerStateEnum.Input6 && inputs.Length >= 6) return inputs[5];
		else if (input == MixerStateEnum.Input7 && inputs.Length >= 7) return inputs[6];
		else if (input == MixerStateEnum.Input8 && inputs.Length >= 8) return inputs[7];

        return base.GetCameraComponent(input);
    }

    protected override OutlinedButtonComponent GetButton(MixerStateEnum input, bool wantsOutput)
	{
		if (!wantsOutput) return null;
		if (input == MixerStateEnum.Input1) return internalOutput1Button;
		else if (input == MixerStateEnum.Input2) return internalOutput2Button;
		else if (input == MixerStateEnum.Input3) return internalOutput3Button;
		else if (input == MixerStateEnum.Input4) return internalOutput4Button;
		else if (input == MixerStateEnum.Input5) return internalOutput5Button;
		else if (input == MixerStateEnum.Input6) return internalOutput6Button;
		else if (input == MixerStateEnum.Input7) return internalOutput7Button;
		else if (input == MixerStateEnum.Input8) return internalOutput8Button;

		return base.GetButton(input, wantsOutput);
	}

    protected override Button GetButton(MixerStateEnum input)
	{
		if (input == MixerStateEnum.Input1) return internalInput1Button;
		else if (input == MixerStateEnum.Input2) return internalInput2Button;
		else if (input == MixerStateEnum.Input3) return internalInput3Button;
		else if (input == MixerStateEnum.Input4) return internalInput4Button;
		else if (input == MixerStateEnum.Input5) return internalInput5Button;
		else if (input == MixerStateEnum.Input6) return internalInput6Button;
		else if (input == MixerStateEnum.Input7) return internalInput7Button;
		else if (input == MixerStateEnum.Input8) return internalInput8Button;

		else if (input == MixerStateEnum.InputMP1) return internalInputMP1Button;
		else if (input == MixerStateEnum.InputMP2) return internalInputMP2Button;
		else if (input == MixerStateEnum.InputSRC) return internalInputSRCButton;
		else if (input == MixerStateEnum.InputBlack) return internalInputBlackButton;

        return base.GetButton(input);
    }
	#endregion
}
