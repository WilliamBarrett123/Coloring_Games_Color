using System.Collections.Generic;
using UnityEngine;

public class ShopController : MonoBehaviour
{
	public static ShopController Instance;

	private List<shopData> lstShopData;

	[SerializeField]
	private int CurrentAppLaunchForShop;

	public int ShopOpenCount;

	public bool IsAlreadyShow;

	public static bool IsValidCountryForShop;

	public string detectedCountryCode;

	public string ShopURLBook => null;

	public string ShopURL => null;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public string getUrlByID(int id)
	{
		return null;
	}

	public static void OpenExternalURL(string url)
	{
	}
}
