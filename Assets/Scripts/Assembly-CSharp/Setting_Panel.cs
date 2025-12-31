using UnityEngine;

public class Setting_Panel : MonoBehaviour
{
	public static Setting_Panel Instance;

	[SerializeField]
	private GameObject TabSelectionPanel;

	[SerializeField]
	private GameObject SelectionDetailsPanel;

	[SerializeField]
	private GameObject WhyItsFreeBadgeObj;

	[SerializeField]
	private GameObject parentSectionTab;

	[SerializeField]
	private string CurrentOpenTab;

	[HideInInspector]
	public bool isInstaNotificationOnceShow1;

	private int ShowRateUsPopup;

	private int NextDisplayShopCount;

	private int TotalTimeShowShopCount;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void setPos()
	{
	}

	private void setXPos()
	{
	}

	private void Start()
	{
	}

	public void onShopPanalShow()
	{
	}

	public void OpenSettingsScreen(string currentScreen)
	{
	}

	private void OnDisable()
	{
	}

	private void onMoreAppData()
	{
	}

	private void CheckAndFireAnimation(string TabName)
	{
	}

	private void checkBtnBadges()
	{
	}

	public void onTabButtonClicked(GameObject thisGameObject)
	{
	}

	private void OpenCloseTabSelectionDetails(string thisGameObjectName, bool isOpen)
	{
	}

	public void onCloseButtonPressed(GameObject thisGameObject)
	{
	}

	private void Close()
	{
	}

	private void DisplayOtherPopupOnScreen(int SessionCount)
	{
	}

	private void IsShowShopOnThisLaunch()
	{
	}

	private void DisplayShopScreenPopup()
	{
	}

	private void showEnjoyingGamePopup()
	{
	}

	public void OnLikeUsButtonClicked()
	{
	}

	public void OnDislikeButtonClicked()
	{
	}

	private void displayReviewPopup()
	{
	}

	private void UpdateSettingTabButtonNavigationDirection()
	{
	}
}
