using System.Collections.Generic;
using UnityEngine;

public class ODRPatchManager : MonoBehaviour
{
	public static ODRPatchManager Instance;

	private string PatchFileName;

	public List<BundleData> lstUpdateRequiredBundles;

	public PatchInfo objPatchInfo;

	private void Awake()
	{
	}

	public void readPatchBundleData()
	{
	}

	public void writePatchBundleData(string bundleName, int downloadedOnCode)
	{
	}

	public void SavePatchBundleData()
	{
	}
}
