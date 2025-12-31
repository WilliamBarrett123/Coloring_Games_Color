using System.Xml.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public class StickerScreen : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler
{
	public static StickerScreen Instance;

	public string DefaultButtonOpen;

	public GameObject BtnContainer;

	public GameObject ScreenContainer;

	public GameObject ScreenDotContainer;

	private string selectedButton;

	private GameObject _SelectedScreen;

	private GameObject _SelectedScreenDotObj;

	public GameObject badge;

	private XElement[] StickerArray;

	private XElement[] ToyArray;

	private XElement[] StampArray;

	private Vector2 touchDownPos;

	private Vector2 SwipeMovePosition;

	private int direction;

	private float _defaultContainerWidth;

	private float _lastSwipePos;

	private int currentPage;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void onCloseButtonClick()
	{
	}

	public void onCategoryButtonClick(GameObject Btn)
	{
	}

	private void showOrHideStickerCategory(string btnName)
	{
	}

	void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
	{
	}

	void IDragHandler.OnDrag(PointerEventData eventData)
	{
	}

	private void OnSwipe(int SwipeDirection)
	{
	}

	private void StartAnimation()
	{
	}

	private void OnDisable()
	{
	}
}
