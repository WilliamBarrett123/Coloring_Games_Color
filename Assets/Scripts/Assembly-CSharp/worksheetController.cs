using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class worksheetController : MonoBehaviour
{
	[Serializable]
	public class Worksheets
	{
		public int id;

		public string WorksheetType;

		public string assetBundleName;

		public bool isBundleNewAvaiable;

		public bool isBundleDownloaded;

		public bool isStartBundleDownload;

		public Worksheets(int id, string WorksheetType, string assetBundleName, bool isBundleNewAvaiable = true, bool isBundleDownload = false)
		{
		}
	}

	[Serializable]
	public class UserWorksheetsData
	{
		public int id;

		public bool isUpdated;

		public UserWorksheetsData(int id)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CFillWorksheetDownloadBundleFromCache_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public worksheetController _003C_003E4__this;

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
		public _003CFillWorksheetDownloadBundleFromCache_003Ed__20(int _003C_003E1__state)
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

	public static worksheetController Instance;

	[HideInInspector]
	public static bool IsWorksheetModuleEnable;

	public List<Worksheets> lstWorksheets;

	[HideInInspector]
	public int downloadSize;

	[HideInInspector]
	public int currentlyZoomWorksheet;

	[SerializeField]
	private List<Sprite> lstOfWorksheetSprite;

	public List<int> freeWorksheetNumber;

	private int DefaultWorksheetBundle;

	private bool isFillWorksheetVerification;

	public static bool isAnyDownloading;

	private int assetBundleId_last;

	public List<string> lstManuallyDownloaded;

	public static event Action<int, bool> OnWorksheetDownloadCompleted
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

	private void Start()
	{
	}

	public string getWorksheetName(int WorksheetID)
	{
		return null;
	}

	public bool isWorksheetBundleDownloaded(int WorksheetID)
	{
		return false;
	}

	public bool isWorksheetBundleDownloading(int WorksheetID)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CFillWorksheetDownloadBundleFromCache_003Ed__20))]
	private IEnumerator FillWorksheetDownloadBundleFromCache()
	{
		return null;
	}

	public string GetWorksheetBundleName()
	{
		return null;
	}

	public Sprite getSpriteFromDownloadAsset(int CurrentWorksheetId)
	{
		return null;
	}

	public void DownloadAssetFromServer(int assetBundleId)
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	private void addValueInPref(int Val)
	{
	}

	private List<string> RemoveDuplicateValueFromString(string str)
	{
		return null;
	}

	private string ListOfCertificateBundlePref(List<string> lst)
	{
		return null;
	}
}
