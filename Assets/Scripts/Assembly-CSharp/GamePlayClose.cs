using System;
using System.Runtime.CompilerServices;
using PaintCraft.Controllers;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayClose : MonoBehaviour
{
	private GameObject HandObj;

	private bool isClose;

	[SerializeField]
	private Slider slidermenu;

	[SerializeField]
	private GameObject BlackBackground;

	private CanvasController Canvas;

	public static GamePlayClose Instance;

	private Transform Previousbutton;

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

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	public void CloseButtonStatusFromPixel(bool isActive)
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

	private void CloseCamera()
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

	private void Start()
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

	public void OnEraseScaleChangeButton(Transform PressedButton)
	{
	}

	private void OnApplicationFocus(bool focusStatus)
	{
	}

	private void HighlightNextButtonWithDelay()
	{
	}
}
