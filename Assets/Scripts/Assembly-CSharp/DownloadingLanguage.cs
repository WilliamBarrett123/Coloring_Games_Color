using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class DownloadingLanguage : MonoBehaviour
{
	public static DownloadingLanguage Instance;

	[SerializeField]
	private Text txt_progres;

	[SerializeField]
	private Text Txt_content;

	[SerializeField]
	private Transform btn_close;

	private bool IsEventInvoke;

	private bool IscloseDuetoInterntet;

	private string DeviceLanguage;

	private Font requiredFont;

	private bool isShowError;

	private string folderName;

	private bool IsDownloadingStart;

	public static event Action DownloadPopClose
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void EnableCloseButton()
	{
	}

	public void WaitLanguagePackDownloadScreen()
	{
	}

	private void ShowContinueInEnglish()
	{
	}

	public void AutoCloseScreen()
	{
	}

	private void ChangeDownloadingText()
	{
	}

	public void OnClosebuttonClicked(Transform PressedButton)
	{
	}

	public bool OnBackButton()
	{
		return false;
	}

	public void OnInternetClose()
	{
	}

	private void RemoveSelectLangugaePopup()
	{
	}

	private void CallIntialHelp()
	{
	}

	private void OnDisable()
	{
	}

	private void AssetDownloadProgress(AssetInfo _AssetInfo)
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}
}
