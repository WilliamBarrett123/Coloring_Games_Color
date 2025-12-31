using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AssetBundleDownloader : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public AssetInfo assetInfo;

		internal bool _003CCacheOrDownloadAssetBundle_003Eb__0(AssetInfo x)
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003CCacheOrDownloadAssetBundle_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetInfo assetInfo;

		public AssetBundleDownloader _003C_003E4__this;

		private _003C_003Ec__DisplayClass17_0 _003C_003E8__1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CCacheOrDownloadAssetBundle_003Ed__17(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public static AssetBundleDownloader Instance;

	public static List<string> lstUseS3ForiOSBundleNames;

	public List<string> lstNewPackToDownload_ImageBundle;

	public List<AssetInfo> lstAssetPackDownloadQueue;

	private string currentDownloadingBundle;

	public static bool IsUseAWSFlow => false;

	public static event Action<AssetInfo> OnDownloadedAssetBundle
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

	public static event Action<AssetInfo> AssetDownloadProgress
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

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	public void SetAssetPackInQueueForDownload(AssetInfo assetInfo)
	{
	}

	public void StartDownloadLanguageBundle(AssetInfo _AssetInfo)
	{
	}

	[IteratorStateMachine(typeof(_003CCacheOrDownloadAssetBundle_003Ed__17))]
	private IEnumerator CacheOrDownloadAssetBundle(AssetInfo assetInfo)
	{
		return null;
	}

	public void FireDownloadProgressEvent(AssetInfo assetInfo)
	{
	}

	public bool IsExtractedBundleFound(AssetInfo assetInfo)
	{
		return false;
	}
}
