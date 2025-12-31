using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using UnityEngine;

public class MultiUserController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003COnResetData_003Ed__41 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MultiUserController _003C_003E4__this;

		private List<string> _003CFileNameList_003E5__2;

		private int _003Ci_003E5__3;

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
		public _003COnResetData_003Ed__41(int _003C_003E1__state)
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

	public static MultiUserController Instance;

	private string DefaultChildName;

	[HideInInspector]
	public string CurrentActiveChildName;

	[HideInInspector]
	public bool isEnableShowCase;

	private bool _IsRateUsFlowEnable;

	private bool isLoadFirstTime;

	private int stickerResetHours;

	private string allUserData_XML_Name;

	private string currentUser_XML_Name;

	public static int CurrentVersionForUpdateXML;

	public int CurrentAPIVersion;

	private XDocument xdoc_allUserData;

	private XDocument xdoc_currentUser;

	private WaitForSeconds _delay1;

	[HideInInspector]
	public bool IsRateUsFlowEnable => false;

	public bool IsNativeShareEnable => false;

	public static event Action onCurrentChildChange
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

	public static event Action onVisibleModeChange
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

	public static event Action<string> onRemoveCurrentChildData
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

	public static event Action onLoadChildData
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

	private void UpdateNewTagPrefrenceForNewUser()
	{
	}

	private void OnEnable()
	{
	}

	private static int getSDKInt()
	{
		return 0;
	}

	private static string getSDKVersionString()
	{
		return null;
	}

	private void OnDestroy()
	{
	}

	private void OnDisable()
	{
	}

	private void CheckForUpdateXMLFileOrNot()
	{
	}

	private void ParseDataFiles()
	{
	}

	private XDocument createIfChildFileNotAvaiable()
	{
		return null;
	}

	private void CheckForLastOpenedDate(bool isForcefullyDelete = false)
	{
	}

	[IteratorStateMachine(typeof(_003COnResetData_003Ed__41))]
	private IEnumerator OnResetData()
	{
		return null;
	}

	public List<string> LoadCreatedUserDataFromAddUser()
	{
		return null;
	}

	private DateTime GetCurrentDateTime()
	{
		return default(DateTime);
	}

	public void SetCurrentActiveChild(string childName, bool isChildChange = false)
	{
	}

	public void SaveAllChildDataXML()
	{
	}

	public void SaveCurrentActiveChildDataXML()
	{
	}

	public void RemoveChildFromAllUserData(string childName)
	{
	}

	public void SetCurrentChildModeValue(string PrefsName, string Value, bool isSaveFile = true)
	{
	}

	public void SetCurrentChildValue(string PrefsName, string Value, bool isSaveFile = true)
	{
	}

	public int GetCurrentChildValueInt(string PrefsName)
	{
		return 0;
	}

	public string GetCurrentChildValueString(string PrefsName)
	{
		return null;
	}

	public bool GetCurrentChildValueBool(string PrefsName)
	{
		return false;
	}

	public float GetCurrentChildValueFloat(string PrefsName)
	{
		return 0f;
	}

	public void OnWriteReportData(string Equation, string ModeName, int Retry)
	{
	}

	public void OnWriteStickersData(string name, string parentName)
	{
	}

	public void OnWriteStampData(string name, string parentName)
	{
	}

	public void OnWriteGiftData(string name)
	{
	}

	public void onCurrentChildData(string NameData, bool isSaveFile = true)
	{
	}

	private void onCurrentChildUpdateExistingPref(string NameData, string NameValue, bool isSaveFile = true)
	{
	}

	private void onOtherChildUpdateExistingPref(string NameData, string NameValue)
	{
	}

	private void onCurrentChildUpdateData(string NameData, string NameValue, bool isSaveFile = true)
	{
	}

	private void onOtherChildUpdateData(string NameData, string NameValue)
	{
	}

	public XElement getCurrentChildData(string NameData)
	{
		return null;
	}

	public bool isGiveShowCaseCount()
	{
		return false;
	}

	public void OnAddNewUser(string StudentName, bool IsCurrentActive = false)
	{
	}

	public void ToSetBoolValuesOfUsers(string StudentName)
	{
	}

	public bool IsStudentAddAlready(string StudentName)
	{
		return false;
	}

	public void OnDeleteXml(string StudentName)
	{
	}

	public void OnEditUserDetails(string newXmlName, string oldXmlName)
	{
	}

	public int CheckUsersCount()
	{
		return 0;
	}

	private void LucasRoomBundleDownloadComplete(AssetInfo info)
	{
	}
}
