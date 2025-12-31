using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class LocaleText_uGUI : MonoBehaviour
{
	private Font defaultFont;

	public string txtID;

	private Text thisText;

	public bool iswrappingfixrequired;

	public bool englishText;

	public float delayedLoad;

	public bool isUpdateFont_devanagari;

	public bool isFadeOutColor;

	[SerializeField]
	private bool IsLucasFriendstext;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnLocaleChanged(Locale locale)
	{
	}

	private void stringconversion()
	{
	}
}
