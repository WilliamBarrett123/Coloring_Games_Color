using UnityEngine;

public class KeyboardNavigationController : MonoBehaviour
{
	public static KeyboardNavigationController Instance;

	public bool isKeyBoardHelpShowingOnLaunch;

	public static bool isKeyBoardNavigation;

	[SerializeField]
	public GameObject HighlightImage;

	[SerializeField]
	private Transform canvas;

	private Quaternion quaternionZero;

	[HideInInspector]
	public KeyCode ChromReturn;

	public GameObject EventSystem;

	[SerializeField]
	private Texture2D defaultCursor;

	[SerializeField]
	private Texture2D clickCursor;

	[SerializeField]
	public GameObject wifiObject;

	private bool storelastStatus;

	private void Awake()
	{
	}

	private void CheckInternetConnection()
	{
	}

	private void DisableWifiButton()
	{
	}

	private void OnDisable()
	{
	}

	public bool isChromeBook()
	{
		return false;
	}

	public void SetHighlightImageForSelectedUI(GameObject SelectedObject, float Updated_YPos = 0f)
	{
	}

	private void SetImageRectForHover(RectTransform HighlightImageRect, GameObject SelectedObject, float Updated_YPos = 0f)
	{
	}

	public void ResetHighlightImageProperties()
	{
	}

	private void setDefaultCursor()
	{
	}

	private void setClickCurson()
	{
	}
}
