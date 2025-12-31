using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AddEditUserPopUp : MonoBehaviour
{
	[HideInInspector]
	public GameObject AddChildSettingScreen;

	[SerializeField]
	private GameObject OptionSelection;

	[SerializeField]
	private GameObject HintImage;

	[SerializeField]
	private GameObject goStudentDetail;

	[SerializeField]
	private GameObject Addbtn;

	[SerializeField]
	private GameObject btnShare;

	[SerializeField]
	private Image StopToggle;

	private List<string> lstStudentName;

	private GameObject selectChild;

	private string CurrentChildName;

	private int TotalChildUserCount;

	private bool isChildChange;

	private GameObject FirstChildObject;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
	}

	private void DisableDeleteButtonEffectForOneUser()
	{
	}

	private void onCurrentChildChange()
	{
	}

	private void DisplayStudentData(string studentName)
	{
	}

	public void SetScrollPosition(bool checkFromNew = false)
	{
	}

	private void DoAddbtnVisible()
	{
	}

	private void InstantiateStudentRow()
	{
	}

	public void DestroyHelp()
	{
	}

	public void OnAddBtnClick(GameObject thisGameObject)
	{
	}

	private void AddUser()
	{
	}

	public void OnEditClicked(GameObject btnParent)
	{
	}

	private void editChild()
	{
	}

	public void OnDeleteClicked(GameObject btnParent)
	{
	}

	private void deleteChild()
	{
	}

	private void ToggleOnTextColor(GameObject thisGameObject)
	{
	}

	private void ToggleOffTextColor(GameObject thisGameObject)
	{
	}

	public void OnClosebtnClick(GameObject thisGameObject)
	{
	}

	private void onClose()
	{
	}

	public void onShareClick(GameObject thisGameObject)
	{
	}

	public void OnBoolChange(Toggle IsonToggle)
	{
	}

	private void onShare()
	{
	}
}
