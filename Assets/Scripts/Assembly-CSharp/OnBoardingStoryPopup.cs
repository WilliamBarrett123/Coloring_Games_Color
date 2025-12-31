using UnityEngine;
using UnityEngine.UI;

public class OnBoardingStoryPopup : MonoBehaviour
{
	[SerializeField]
	private Sprite OnEnablePage;

	[SerializeField]
	private Sprite OnDisablePage;

	[SerializeField]
	private Image s1Play;

	[SerializeField]
	private Image s2Play;

	[SerializeField]
	private Image s3Play;

	[SerializeField]
	private Image s4Play;

	[SerializeField]
	private Image s5Play;

	[SerializeField]
	private Image Dot1;

	[SerializeField]
	private Image Dot2;

	[SerializeField]
	private Text s1Text;

	[SerializeField]
	private Text s2Text;

	[SerializeField]
	private Text s3Text;

	[SerializeField]
	private Text s4Text;

	[SerializeField]
	private Text s5Text;

	[SerializeField]
	private Sprite PlayIcon;

	[SerializeField]
	private Sprite PauseIcon;

	[SerializeField]
	private GameObject Sound1;

	[SerializeField]
	private GameObject Sound2;

	[SerializeField]
	private GameObject Sound3;

	[SerializeField]
	private GameObject Sound4;

	[SerializeField]
	private GameObject Sound5;

	private int S1;

	private int S2;

	private int S3;

	private int S4;

	private int S5;

	private Color32 normalColor;

	private Color32 playColor;

	[SerializeField]
	private ScrollRect scrollRect;

	[SerializeField]
	private GameObject ViewPort;

	private bool isMusicAvailable;

	private int isPlaying;

	private int value;

	private int pageno;

	private float animationTime;

	private float delayforAnimation;

	private float lastposition;

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void DefaultUI()
	{
	}

	public void OnClickSound1()
	{
	}

	public void OnClickSound2()
	{
	}

	public void OnClickSound3()
	{
	}

	public void OnClickSound4()
	{
	}

	public void OnClickSound5()
	{
	}

	public void ButtonSet(bool _sound1, bool _sound2, bool _sound3, bool _sound4, bool _Sound5)
	{
	}

	public void TextColorSet(Color32 _s1color, Color32 _s2color, Color32 _s3color, Color32 _s4color, Color32 _s5color)
	{
	}

	public void TextAnchorSet(TextAnchor _s1Alignment, TextAnchor _s2Alignment, TextAnchor _s3Alignment, TextAnchor _s4Alignment, TextAnchor _s5Alignment)
	{
	}

	public void IconSet(Sprite s1PlayIcon, Sprite s2PlayIcon, Sprite s3PlayIcon, Sprite s4PlayIcon, Sprite s5PlayIcon)
	{
	}

	public void CheckMusic()
	{
	}

	public void ChangePage()
	{
	}

	private void changebool()
	{
	}

	public void OnValueChanged_Scroll(Vector2 velocity)
	{
	}
}
