using UnityEngine;
using UnityEngine.UI;

public class GamePlayCloseCC : MonoBehaviour
{
	public static GamePlayCloseCC Instance;

	private GameObject BlackBackground;

	private GameObject HandObj;

	private bool isClose;

	[SerializeField]
	public Slider slidermenu;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	public void OnCloseButtonPressed(GameObject thisGameObject)
	{
	}

	public void OnCloseSlider(Slider slider)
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

	public void ResetSlider()
	{
	}

	private void OnApplicationPause()
	{
	}
}
