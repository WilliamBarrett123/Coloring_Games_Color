using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Video;

public class OurStoryDownloadController : MonoBehaviour
{
	public static OurStoryDownloadController Instance;

	private bool IsCalledFromDownload;

	private UnityWebRequest wwwdownload;

	[HideInInspector]
	public string videopath;

	[HideInInspector]
	public bool isVideoCurrentDownload;

	[HideInInspector]
	public VideoClip rveducation;

	private AssetBundle videoBundle;

	private string bundleName;

	private string youTubeURL;

	public static event Action<bool> OnVideoDownloadCompleted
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

	public static event Action<float> OnVideoDownloadProcess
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

	private void Start()
	{
	}

	public void StartVideoDownloading()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	public bool isVideoDownloadAtPath()
	{
		return false;
	}

	public bool isVideoDownloadAtPathForShare()
	{
		return false;
	}

	public void getYoutubeLink()
	{
	}

	private void openLink()
	{
	}
}
