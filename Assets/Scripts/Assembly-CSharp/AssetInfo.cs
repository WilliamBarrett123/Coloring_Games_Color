using System;
using UnityEngine;

[Serializable]
public class AssetInfo
{
	public AssetBundle myAsset;

	public byte[] byteData;

	public string Name;

	public int downloadPriority;

	public float DownloadTotalSize;

	public float Progress;

	public MyAssetBundleStatus Status;

	public Hash128 hashString;

	public string ErrorDesc;

	public bool isBackgroundDownload;

	public bool isGameLanguage;

	public bool isODRPatchBundle;

	public bool isUseS3ForiOSPatch;

	public bool isPatchBundleUpdate;

	public AssetCategory Category => default(AssetCategory);

	public string URL => null;
}
