using System;

[Serializable]
public class ImageData
{
	public string ImageName;

	public bool isfullcompleted;

	public bool ishalfcompleted;

	public int SequenceNumber;

	public bool isReset;

	public bool isDownloaded;

	public ImageData(string _ImageName, bool _isfullcompleted, bool _ishalfcompleted, int _SequenceNumber, bool _isReset = false, bool _isDownloaded = true)
	{
	}
}
