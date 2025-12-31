using UnityEngine;
using UnityEngine.UI;

public class SelectLanguagePopup : MonoBehaviour
{
	[SerializeField]
	private Transform btn_close;

	[SerializeField]
	private Transform Content_Filtered;

	[SerializeField]
	private Transform Content_All;

	[SerializeField]
	private Transform CloneObject;

	[SerializeField]
	private Transform btnContinue;

	[SerializeField]
	private Transform btnOtherLang;

	[SerializeField]
	private Transform btnEnglishLang;

	[SerializeField]
	private Transform ScrollContent;

	[SerializeField]
	private Color selectedMainColor;

	[SerializeField]
	private Color SelectedSubColor;

	[SerializeField]
	private Color defaultMainColor;

	[SerializeField]
	private Color defaultSubColor;

	private string DefaulSelectedLangagueCode;

	private string DeviceLanguage;

	public GameObject Feedbackbtn;

	public Text Title;

	public Text title_filtered;

	public Text title_All;

	private string detectedRegion;

	private bool isOtherSelected;

	private string otherSelectedCode;

	private Transform selectedItemForScroll;

	[SerializeField]
	private GameObject topShadow;

	[SerializeField]
	private GameObject bottomShadow;

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	private void ManageLanguageScreenPosition()
	{
	}

	private void UpdateLayout()
	{
	}

	private void FillLanguagesButtons()
	{
	}

	private void EnableLayoutAfterDelay()
	{
	}

	private void GenerateLanguageBlock(Locale locale, Transform parent)
	{
	}

	private void SetSelectedItem(string TappedItemCode, bool isFromStart = false)
	{
	}

	private void SetTextColor(bool isSelected, Transform currentItem)
	{
	}

	private void ScrollToSelectedItem()
	{
	}

	public void OnButtonOtherLangClick(Transform thisTransform)
	{
	}

	public void OnButtonEnglishLangClick(Transform thisTransform)
	{
	}

	public void OnButtonLanguageItemClick(Transform thisTransform)
	{
	}

	public void OnContinueButtonClick(Transform thisObjest)
	{
	}

	public void OnBackbuttonClicked(Transform PressedButton)
	{
	}

	public void onTranslationFeedbackButtonClicked(Transform thisTransform)
	{
	}

	public void OnScrollValueChanged(Vector2 value)
	{
	}

	private void OnClose()
	{
	}

	private void DownlaodpopClosed()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	private void SetKeyboardNavigations()
	{
	}

	private void AddIntoSelectableList(GameObject selectableGameobject, bool IsAddInDefault = false)
	{
	}

	private void SetButtonNavigationsDirections(Transform TempTransform)
	{
	}

	public void OnBackButton()
	{
	}
}
