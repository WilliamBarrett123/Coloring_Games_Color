using UnityEngine;
using UnityEngine.UI;

public class Setting_Home : MonoBehaviour
{
	public static Setting_Home Instance;

	[SerializeField]
	private Sprite pagingEnable;

	[SerializeField]
	private Sprite pagingDisable;

	[SerializeField]
	private Image page_1;

	[SerializeField]
	private Image page_2;

	[SerializeField]
	private Image page_3;

	private int instCurrentPage;

	private float instNextAnimationTime;

	private string url;

	[SerializeField]
	private AudioSource thisAudioSource;

	[SerializeField]
	private GameObject soundPlayGameobject;

	[SerializeField]
	private GameObject instagramContent;

	[SerializeField]
	private GameObject instagramContentShop;

	[SerializeField]
	private GameObject goSpeechAudio;

	[SerializeField]
	private GameObject goSpeechText;

	[SerializeField]
	private GameObject btnYoutubeVideo;

	[SerializeField]
	private GameObject btnRateUs;

	[SerializeField]
	private GameObject btnRateUs_2;

	[SerializeField]
	private GameObject btnOurstory;

	[SerializeField]
	private GameObject btnOurstory_2;

	[SerializeField]
	private GameObject btnPrintable_2;

	[SerializeField]
	private GameObject feedbackbtn;

	[SerializeField]
	private GameObject SocialPanel;

	[SerializeField]
	private GameObject SocialPanel_2;

	[SerializeField]
	private Selectable BtnHomebutton;

	[SerializeField]
	private Selectable sound_0;

	private Slider ProgressBarParent;

	private Text txtRemainingTime;

	private Text txtCurrentTime;

	private int CurrentPlayClip;

	private float playedTime;

	private float remainingplayedTime;

	[SerializeField]
	private Text txt_msg;

	[SerializeField]
	private Text txt_dave;

	[SerializeField]
	private Text txt_founderof;

	[SerializeField]
	private Text txt_parent;

	private GameObject MainMovebleContent;

	private Transform DownloadProgress;

	private Text txtDownloadProgress;

	[SerializeField]
	private Text speechContent;

	[SerializeField]
	private Transform withShop_content;

	[SerializeField]
	private Transform withoutShop_content;

	private int SessionCount;

	[SerializeField]
	private GameObject BannerMessage;

	[SerializeField]
	private VerticalLayoutGroup RightPanellayout;

	public Font BGFont;

	private Transform currentPlayedTransform;

	private bool _isAnySpeechDownloading;

	private bool isDownloadingBundle;

	public ScrollRect scroll;

	private float delayforAnimation;

	private float lastposition;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	public void onTranslationFeedbackButtonClicked(Transform thisTransform)
	{
	}

	private void UpdateTextInHindiMarathi()
	{
	}

	public void UpdateRightSizeButtonsVisibility()
	{
	}

	public void UpdateRightSizeButtonsVisibilityIOS(bool videoDownloaded = false)
	{
	}

	private void OnVideoDownloadCompletedEvent(bool isresult)
	{
	}

	public void EnableDisablePlayIcon()
	{
	}

	public void OnShareClick()
	{
	}

	private void OnShare()
	{
	}

	private void AssetDownloadProgress(AssetInfo _AssetInfo)
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	private void OnDisable()
	{
	}

	private void OnLocaleChanged(Locale locale)
	{
	}

	public void onSpeechPlayButtonClicked(Transform thisTransform)
	{
	}

	public void onSpeechPauseButtonClicked(Transform thisTransform)
	{
	}

	public void onSpeechNormalPlayButtonClicked(Transform thisTransform)
	{
	}

	public void StopSoundifPlaying()
	{
	}

	private void ChangeUIWhenChangeSound(int index, bool isOpen, bool isCanStartPlay = true)
	{
	}

	private void CurrentSpeechPlay()
	{
	}

	public void onSocialPlatfomFollowButtonClicked(Transform thisTransform)
	{
	}

	private void openURL()
	{
	}

	public void onRateUsButtonClicked(Transform thisTransform)
	{
	}

	public void onOurStoreVideoButtonClicked(Transform thisTransform)
	{
	}

	private void OurStoreCalled()
	{
	}

	public void onPrintAbleButtonClicked(Transform thisTransform)
	{
	}

	public void OnAnimatedGifsButtonClicked(GameObject thisGameObject)
	{
	}

	public void onYoutubeVideoButtonClicked(Transform thisTransform)
	{
	}

	private void InstagramAnimationMove()
	{
	}

	private void changebool()
	{
	}

	public void OnValueChanged_Scroll(Vector2 velocity)
	{
	}

	public void onValueChangesInScroll(Vector2 pos)
	{
	}

	public void OnShopButtonClick(Transform thisGameObject)
	{
	}

	private void UpdateForParentText()
	{
	}
}
