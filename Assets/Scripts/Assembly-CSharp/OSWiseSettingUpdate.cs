using UnityEngine;

public class OSWiseSettingUpdate : MonoBehaviour
{
	[SerializeField]
	private GameObject thisGameObject;

	[SerializeField]
	private bool isObjectDisable;

	[SerializeField]
	private bool isObjectDisableGoogle;

	[SerializeField]
	private bool isObjectDisableiOS;

	[SerializeField]
	private bool isObjectDisableAmazon;

	[SerializeField]
	private bool isObjectDisableHuawei;

	[SerializeField]
	private bool isObjectDisableWindowStore;

	[SerializeField]
	private bool isChangeSprite;

	[SerializeField]
	private Sprite spriteGoogle;

	[SerializeField]
	private Sprite spriteIOS;

	[SerializeField]
	private Sprite spriteWindowStore;

	[SerializeField]
	private Sprite spriteAmazon;

	[SerializeField]
	private Sprite spriteHuawei;

	private void OnEnable()
	{
	}
}
