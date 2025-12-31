using System.Collections.Generic;
using UnityEngine;

public class OurMissionController : MonoBehaviour
{
	public static OurMissionController Instance;

	private List<int> _listOfAppLaunchCount;

	private List<int> _listOfSettingCount;

	private int _settingCount;

	private int _appLaunchCount;

	private void Awake()
	{
	}

	public bool isShowOurMissionPopup(bool isAppLaunch = true)
	{
		return false;
	}

	private bool IsMultipalOf(int count, int multipalOf)
	{
		return false;
	}
}
