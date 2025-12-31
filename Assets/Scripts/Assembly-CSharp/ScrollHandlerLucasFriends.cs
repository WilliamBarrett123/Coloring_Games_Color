using UnityEngine;
using UnityEngine.UI;

public class ScrollHandlerLucasFriends : MonoBehaviour
{
	private int appsCurrentPage;

	private int shopCurrentPage;

	private float instNextAnimationTime;

	private float instNextShopAnimationTime;

	[SerializeField]
	private Sprite pagingEnable;

	[SerializeField]
	private Sprite pagingDisable;

	[SerializeField]
	private Sprite ShoppagingEnable;

	[SerializeField]
	private Sprite ShoppagingDisable;

	[SerializeField]
	private Image page_1;

	[SerializeField]
	private Image page_2;

	[SerializeField]
	private Image page_3;

	[SerializeField]
	private Image pageshop_1;

	[SerializeField]
	private Image pageshop_2;

	[SerializeField]
	private GameObject AppContent;

	[SerializeField]
	private GameObject ShopContent;

	[SerializeField]
	private GameObject BottomButton;

	public ScrollRect scroll;

	private float delayforAnimation;

	private bool isAllowScroll;

	public ScrollRect scrollShop;

	private float lastposition;

	private void OnEnable()
	{
	}

	private void changebool()
	{
	}

	private void MoreAppsAnimationMove()
	{
	}

	private void ChangeFlag()
	{
	}

	public void OnValueChanged_Scroll(Vector2 velocity)
	{
	}

	private void CheckShopAvailable()
	{
	}

	private void changeboolshop()
	{
	}

	private void ShopAnimationMove()
	{
	}

	public void OnValueChanged_Scroll_ForShop(Vector2 velocity)
	{
	}

	private void OnDisable()
	{
	}
}
