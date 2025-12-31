using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class LoadImage : MonoBehaviour
{
	public string ImageName;

	public string DirName;

	public int TotalLength;

	private Texture2D sprite;

	private int count;

	private Texture2D tex;

	private string FilePath;

	private byte[] _bytes;

	private void OnBecameVisible()
	{
	}

	private void LoadimageFromPath()
	{
	}

	private Texture2D IsImgExistInPersistantPath(string imgName)
	{
		return null;
	}
}
