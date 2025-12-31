using UnityEngine;

public class ShareButtonAnimation : MonoBehaviour
{
	[SerializeField]
	private GameObject AndroidButton;

	[SerializeField]
	private GameObject iOSButton;

	[SerializeField]
	private GameObject WindowsButton;

	private Animator CurrentActiveAnimator;

	private RectTransform thisRectTransform;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void ShareAnimationHightlight()
	{
	}

	private void buttonAnimationAfterHighlight()
	{
	}
}
