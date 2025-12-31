using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;

public class AWSBundleManager : MonoBehaviour, ITypeBundleManager
{
	[CompilerGenerated]
	private sealed class _003CCacheOrDownloadAssetBundle_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetInfo assetInfo;

		public AWSBundleManager _003C_003E4__this;

		public string fullURL;

		private string _003CtempHashString_003E5__2;

		private UnityWebRequest _003Cwww_003E5__3;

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
		public _003CCacheOrDownloadAssetBundle_003Ed__2(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CDownloadManifest_AWS_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetInfo assetInfo;

		public string urlManifest;

		private UnityWebRequest _003Cwww_003E5__2;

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
		public _003CDownloadManifest_AWS_003Ed__3(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CShowProgress_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AWSBundleManager _003C_003E4__this;

		public AssetInfo assetInfo;

		public UnityWebRequest www;

		private WaitForSeconds _003Cwaitfordelay_003E5__2;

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
		public _003CShowProgress_003Ed__5(int _003C_003E1__state)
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

	public static AWSBundleManager Instance;

	private bool isBreakProgress;

	private void Awake()
	{
	}

	[IteratorStateMachine(typeof(_003CCacheOrDownloadAssetBundle_003Ed__2))]
	public IEnumerator CacheOrDownloadAssetBundle(AssetInfo assetInfo, string fullURL)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CDownloadManifest_AWS_003Ed__3))]
	private IEnumerator DownloadManifest_AWS(AssetInfo assetInfo, string urlManifest)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CShowProgress_003Ed__5))]
	private IEnumerator ShowProgress(UnityWebRequest www, AssetInfo assetInfo)
	{
		return null;
	}

	public string IsAssetBundleExistsInCached(string bundleName)
	{
		return null;
	}

	public bool IsBundleDownloaded(string bundleName)
	{
		return false;
	}
}
