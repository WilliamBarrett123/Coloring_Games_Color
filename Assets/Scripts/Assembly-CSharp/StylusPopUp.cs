using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class StylusPopUp : MonoBehaviour
{
	[SerializeField]
	private Image ActualImage;

	[SerializeField]
	private Sprite left1;

	[SerializeField]
	private Sprite left2;

	[SerializeField]
	private GameObject Text1;

	[SerializeField]
	private GameObject Text2;

	[SerializeField]
	private RectTransform left;

	[SerializeField]
	private RectTransform right;

	[SerializeField]
	private Text TitleText;

	private bool allowckick;

	public static event Action<bool> PopUpClosed
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void OnEnable()
	{
	}

	public void close(Transform _transform)
	{
	}

	private void LocaleBasedSetting()
	{
	}

	private void OnDisable()
	{
	}
}
