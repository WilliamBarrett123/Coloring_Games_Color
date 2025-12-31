using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BundleImageHandler : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CcacheCheck_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CcacheCheck_003Ed__12(int _003C_003E1__state)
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

	public static BundleImageHandler Instance;

	public static int imagesInBundleFunPaintAndColorFill;

	public static int imagesInBundleColorbyNumbers;

	public static int imagesInBundleWaterWow;

	private List<ImagesBundleDetails> imagesBundleDetailsList;

	public static event Action<AssetInfo> OnDownloadImageBundle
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

	private void OnDownloadedAssetBundle(AssetInfo info)
	{
	}

	[IteratorStateMachine(typeof(_003CcacheCheck_003Ed__12))]
	private IEnumerator cacheCheck()
	{
		return null;
	}

	private void UpdateData(int defaultValue = -1)
	{
	}

	public void StartDownload(string id = "")
	{
	}

	private void updatePlayerPref(string _name = "")
	{
	}

	public AssetBundle ReturnBundleBasedOnNameImageName(string _name, string modeName)
	{
		return null;
	}

	public string ReturnBundleNameBasedOnNameImageName(string _name)
	{
		return null;
	}
}
