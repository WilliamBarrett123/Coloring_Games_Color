using UnityEngine;
using UnityEngine.UI;

public class LanguageChangeHandler : MonoBehaviour
{
	[SerializeField]
	private Text languageName;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void LocaleManager_OnLocaleChangedEvent(Locale obj)
	{
	}

	private void OnDisable()
	{
	}

	public void OnNextButtonPressed(Transform ClickedButton)
	{
	}

	public void OnPreviousButtonPressed(Transform ClickedButton)
	{
	}
}
