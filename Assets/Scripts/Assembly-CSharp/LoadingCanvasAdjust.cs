using UnityEngine;
using UnityEngine.UI;

public class LoadingCanvasAdjust : MonoBehaviour
{
	public static LoadingCanvasAdjust Instance;

	[SerializeField]
	private CanvasScaler _cs;

	[SerializeField]
	private GameObject Lucas;

	[SerializeField]
	private GameObject Ruby;

	[SerializeField]
	private GameObject LogoImage;

	public float scaleValue;

	public float desiredscale;

	public float AspectRatio;

	[HideInInspector]
	public bool allowScale;

	[HideInInspector]
	public bool allowLogoScale;

	[SerializeField]
	private RectTransform IntroRect;

	private float default_Aspect;

	public float targetAspectRatioHeight;

	public float targetAspectRatioWidth;

	[SerializeField]
	private GameObject LetterBoxGameObject;

	[SerializeField]
	private GameObject splashImage;

	[SerializeField]
	private Camera mainCamera;

	private float firstCallTime;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void AspectHandler()
	{
	}

	private void Update()
	{
	}

	private void LucasRubyPosAdjust()
	{
	}

	private void OnApplicationFocus(bool pause)
	{
	}

	private void UpdateLetterboxing()
	{
	}
}
