using UnityEngine;

public class HighlightColorChange : MonoBehaviour
{
	[SerializeField]
	private Color defaultColor;

	[SerializeField]
	private Color defaultColor_Glow;

	[SerializeField]
	private Color NewSettingScreen;

	public static HighlightColorChange Instance;

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnScreenStatusUpdatedEventFire(bool isStatus, string screenName)
	{
	}
}
