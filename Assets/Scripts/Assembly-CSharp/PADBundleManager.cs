using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Google.Play.AssetDelivery;
using Google.Play.Common;
using UnityEngine;

public class PADBundleManager : MonoBehaviour, ITypeBundleManager
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public PlayAssetBundleRequest BundleRequest;

		public Func<bool> _003C_003E9__0;

		internal bool _003CCacheOrDownloadAssetBundle_003Eb__0()
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003CCacheOrDownloadAssetBundle_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetInfo assetInfo;

		public PADBundleManager _003C_003E4__this;

		private _003C_003Ec__DisplayClass2_0 _003C_003E8__1;

		private PlayAsyncOperation<ConfirmationDialogResult, AssetDeliveryErrorCode> _003CuserConfirmationOperation_003E5__2;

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
	private sealed class _003CShowProgress_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayAssetBundleRequest bundleRequest;

		public AssetInfo assetInfo;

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
		public _003CShowProgress_003Ed__3(int _003C_003E1__state)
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

	public static PADBundleManager Instance;

	private void Awake()
	{
	}

	[IteratorStateMachine(typeof(_003CCacheOrDownloadAssetBundle_003Ed__2))]
	public IEnumerator CacheOrDownloadAssetBundle(AssetInfo assetInfo, string fullURL)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CShowProgress_003Ed__3))]
	private IEnumerator ShowProgress(PlayAssetBundleRequest bundleRequest, AssetInfo assetInfo)
	{
		return null;
	}
}
