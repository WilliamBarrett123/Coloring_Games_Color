using System.Collections.Generic;
using UnityEngine;

public class AssetBundleManager : MonoBehaviour
{
	public static AssetBundleManager Instance;

	public static bool isErrorWhileDownloadDetectedLang;

	public static bool isLanguageDownloadSkiped;

	public static bool isEnableConnectionError;

	public static AssetBundle currentLangBundle;

	public static Dictionary<string, AssetInfo> dictDownloadedBundles;

	public static string engBundleName;

	[HideInInspector]
	public bool isDownloadingCanceledForcefully;

	[HideInInspector]
	public bool calledFromInternetError;

	[HideInInspector]
	public float downloadingProgress;

	public static bool isLanguagePatchBundleDownloading;

	public bool IsNoInternetPopupCalled;

	public GameObject loading;

	public bool isFirstLaunchDetection;

	public static string assetNameSpeech;

	public static string assetNameMoreAppsBanner;

	public static string assetNameLucasGardenBundle;

	public static string imageBundlePartialName;

	public static string LucasRoomRevampBundle;

	public static bool IsLucasRoomRevampBundleDownloadRequest;

	public string FirstLaunchDownloadingBundle => null;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	private static string checkForLangNewName(string _audioClipName)
	{
		return null;
	}

	public static AudioClip LoadAudioFromAssetBundle(string _audioClip)
	{
		return null;
	}

	private void LoadSoundBundle()
	{
	}

	public void LoadEnglishBundle()
	{
	}

	private void LoadPatchSoundBundle()
	{
	}

	public bool isBundleContains(string assetName)
	{
		return false;
	}

	public AssetBundle GetAssetBundle(string assetName)
	{
		return null;
	}

	public void DownloadSpeechBundle()
	{
	}

	public void DownloadBannerBundle()
	{
	}

	public void LoadLucasGardenBundle()
	{
	}

	public void LoadLucasRoomRevampBundle()
	{
	}

	public bool IsSpeechBundleDownloaded()
	{
		return false;
	}

	public AudioClip GetAssetBundleSoundForSpeech(string SoundName)
	{
		return null;
	}

	public Sprite GetAssetBundleImageForBanner(string BannerName)
	{
		return null;
	}

	private void CallOnCloseEventOnNointernet()
	{
	}

	public void UnLoadAssetBundle(string assetBundleName)
	{
	}

	public string GetLocaleNameFromAssetBundle_OLDNames(string bundleName)
	{
		return null;
	}

	public void OnCloseCallEvent()
	{
	}

	public static AssetCategory GetCategoryFromAssetBundleName(string _bundleName)
	{
		return default(AssetCategory);
	}
}
