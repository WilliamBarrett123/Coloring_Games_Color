using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ColorPagesClose : MonoBehaviour
{
	private bool isClose;

	[SerializeField]
	private Slider slidermenu;

	[SerializeField]
	private GameObject BlackBackground;

	[SerializeField]
	private ColorPagesPopUp colorPagesPopUp;

	private bool IsSliderCall;

	public Transform EraserButton;

	[SerializeField]
	private Transform EraserParticle;

	private bool isLevelComplete;

	public static event Action<bool> closingActive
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

	private void OnDisable()
	{
	}

	public void OnCloseSlider(Slider slider)
	{
	}

	private void DisableCloseButton()
	{
	}

	public void OnPointerExit(Slider slider)
	{
	}

	public void OnDragBegin(Slider slider)
	{
	}

	public void OnPointerEnter(Slider slider)
	{
	}

	public void OnDRagingEnd(Slider slider)
	{
	}

	private void OnApplicationPause()
	{
	}

	public void OnEraserButtonPressed(Transform PressedButton)
	{
	}

	private void OnEraserButton()
	{
	}

	public void OnUndoButtonPressed()
	{
	}

	private void OnUndoButton()
	{
	}

	public void OnNextButtonPress()
	{
	}

	private void HighlightNextButtonWithDelay()
	{
	}
}
