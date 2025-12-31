using UnityEngine;

internal class ImagesBundleDetails
{
	private int uniqueId;

	private string bundleName;

	private bool isDownloaded;

	private AssetBundle imageBundle;

	public ImagesBundleDetails(int _id, string _bundleName, bool _isdownloaded)
	{
	}

	public void setImageBundle(AssetBundle recievedBundle)
	{
	}

	public AssetBundle returnBundle()
	{
		return null;
	}

	public string getUniqueIdInStrings()
	{
		return null;
	}

	public int getUniqueId()
	{
		return 0;
	}

	public string returnBundleName()
	{
		return null;
	}

	public void updateDownloadStatus(bool status)
	{
	}

	public bool returnDownloadStauts()
	{
		return false;
	}
}
