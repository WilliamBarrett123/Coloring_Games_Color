using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UI;

public class Showcase : MonoBehaviour
{
	[SerializeField]
	private GameObject ToyScroll;

	[SerializeField]
	private GameObject StickerScroll;

	[SerializeField]
	private GameObject StampScroll;

	[SerializeField]
	private Transform StickerObject;

	[SerializeField]
	private Transform StampObject;

	[SerializeField]
	private Transform PagingObject;

	private int pageCount;

	private List<float> valueList;

	private GameObject Paging_Panel;

	private GameObject CurrentActivePanel;

	private GameObject Showcase_Content;

	private int StickersDataCount;

	private int GiftsDataCount;

	private int StampsDataCount;

	private Vector3 Vector3One;

	private Vector3 Vector3Zero;

	private void Start()
	{
	}

	public void OnBackBtnPressed()
	{
	}

	private void SetBottomPaging(string CurrentCaseName)
	{
	}

	private void PagingEnable()
	{
	}

	private void LoadToyData(XElement[] giftsArray)
	{
	}

	private void LoadStickerData(XElement[] stickersArray)
	{
	}

	private void LoadStampData(XElement[] stampsArray)
	{
	}

	public void onTapCase(GameObject thisGameObject)
	{
	}

	private void OnEnableDisableButton(GameObject thisGameObject, bool isEnable)
	{
	}

	public void OnValueChangedScrollbar(Scrollbar value)
	{
	}

	public void PointerEnter(Transform sticker)
	{
	}

	public void PointerExit(Transform sticker)
	{
	}
}
