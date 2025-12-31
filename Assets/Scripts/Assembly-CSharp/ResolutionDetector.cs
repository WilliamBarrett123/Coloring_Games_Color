using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ResolutionDetector : MonoBehaviour
{
	public static ResolutionDetector Instance;

	private Vector2 currentResolution;

	private Vector2 detectedResoltion;

	[HideInInspector]
	public float AspectRatio;

	[HideInInspector]
	public ScreenType screenType;

	[HideInInspector]
	public ScreenType ourStoryType;

	[HideInInspector]
	public ScreenType moreAppsType;

	[HideInInspector]
	public ScreenType screenTypeSettingScreen;

	[HideInInspector]
	public bool GamePauseEnable;

	private GameObject GamePause;

	public Canvas UICanvasRes;

	private float oldAspect;

	public RectTransform _NotchMain;

	public RectTransform _NotchCHild;

	public float targetAspectRatioHeight;

	public float targetAspectRatioWidth;

	[SerializeField]
	private GameObject LetterBoxGameObject;

	[SerializeField]
	private Camera mainCamera;

	[SerializeField]
	private Camera GameplayCamera;

	public static event Action<Vector2> OnResolutionChangedEvent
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

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnRectTransformDimensionsChange()
	{
	}

	public void CheckResolution()
	{
	}

	private void ReCalculateOnce()
	{
	}

	private void OnApplicationFocus(bool focus)
	{
	}

	private void OnApplicationPause(bool pause)
	{
	}

	private void CalculateAspectRation()
	{
	}

	public void GetNotchInfo()
	{
	}

	public void CheckForPauseGame()
	{
	}

	public void ResumeGame()
	{
	}

	private void UpdateLetterboxing()
	{
	}
}
