using System.Collections;

internal interface ITypeBundleManager
{
	IEnumerator CacheOrDownloadAssetBundle(AssetInfo assetInfo, string fullURL);
}
