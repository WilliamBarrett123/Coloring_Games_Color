using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ODRBundleManager : MonoBehaviour, ITypeBundleManager
{
	[CompilerGenerated]
	private sealed class _003CCacheOrDownloadAssetBundle_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetInfo assetInfo;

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
		public _003CCacheOrDownloadAssetBundle_003Ed__4(int _003C_003E1__state)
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

	public static ODRBundleManager Instance;

	public static string lastDownloadedBundlePath;

	private AssetInfo downloadingAssetInfo;

	private bool isBreakProgress;

	private float lastCalledTime;

	private void Awake()
	{
	}

	[IteratorStateMachine(typeof(_003CCacheOrDownloadAssetBundle_003Ed__4))]
	public IEnumerator CacheOrDownloadAssetBundle(AssetInfo assetInfo, string fullURL)
	{
		return null;
	}

	private void Completed(AsyncOperation operation)
	{
	}

	public void onDownloadedBundlePath(string CountryCode)
	{
	}

	public void onDownloadingBundleProgress(string CountryCode)
	{
	}
}
