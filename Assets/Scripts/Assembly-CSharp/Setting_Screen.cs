using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Setting_Screen : MonoBehaviour
{
	public static Setting_Screen instance;

	[SerializeField]
	private Toggle toggle_Music;

	[SerializeField]
	private Toggle toggle_Sound;

	[SerializeField]
	private Toggle toggle_CharacterIntro;

	[SerializeField]
	private Toggle toggle_paintBorderline;

	[SerializeField]
	private GameObject clearArtGallery;

	[SerializeField]
	private Text txt_paint;

	[SerializeField]
	private Text Paint;

	private bool isEnableToClick;

	private string SocialShare;

	private List<string> lstFollowLink1;

	private string systemLanguage;

	[SerializeField]
	private Text textSelectLangTitle;

	[SerializeField]
	private Text textCurrentLang;

	[SerializeField]
	private Transform Father;

	[SerializeField]
	private Transform Mother;

	[SerializeField]
	private Font FontDefault;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnLangugeButtonEvent(Locale LangaugeLocale)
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

	private void SetLanguageTexts()
	{
	}

	private void FatherMotherPosUpdate()
	{
	}

	private void Reset()
	{
	}

	private void OnSetDefaultSettings()
	{
	}

	private void CountLaunchOfSettingscreen()
	{
	}

	private void shareKidsEducationPopup()
	{
	}

	public void onMusicClick(bool status)
	{
	}

	public void onSoundClick(bool status)
	{
	}

	public void onSelectLanguageClick(GameObject thisGameObject)
	{
	}

	public void onSelectLanguage()
	{
	}

	public void onVisibleModeClick(GameObject thisGameObject)
	{
	}

	private void onVisibleMode()
	{
	}

	public void onShareClick(GameObject thisGameObject)
	{
	}

	private void onShare()
	{
	}

	public void onCharacterIntroClick(bool status)
	{
	}

	public void onClearArtGalleryClicked(Transform ClickedObj)
	{
	}

	public void onAllowpaintOutsideBorderlineClicked(bool status)
	{
	}

	public void OnVideoButtonPressed(Transform Thisbtn)
	{
	}

	public void spawnHideMainScreenButtonPopUp()
	{
	}

	public void spawnGrownUPScreenModifyPopUp()
	{
	}

	private void callFollowFunction()
	{
	}

	private void OnScreenStatusUpdatedEvent(bool IsTrue, string screenName)
	{
	}
}
