using UnityEngine;

public class OurMissionShareShowScript : MonoBehaviour
{
	[SerializeField]
	private GameObject androidShareObject;

	[SerializeField]
	private GameObject iosShareObject;

	private bool isCalledFromSettingScreen;

	private string NativeShareAppName;

	private void Start()
	{
	}

	public void onShareButtonClick(GameObject btn)
	{
	}

	public void SetValueFromSettingScreen()
	{
	}

	private void onNativeButtonPress()
	{
	}

	public void onButtonCloseClick()
	{
	}
}
