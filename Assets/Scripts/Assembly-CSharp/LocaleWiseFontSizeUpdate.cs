using UnityEngine;

public class LocaleWiseFontSizeUpdate : MonoBehaviour
{
	[SerializeField]
	private bool IsForparentstext;

	[SerializeField]
	private bool customFontSize;

	[SerializeField]
	private int fontsize;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnLocaleChanged(Locale locale)
	{
	}
}
