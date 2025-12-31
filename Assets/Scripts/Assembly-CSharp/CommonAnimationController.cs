using System;
using UnityEngine;

public class CommonAnimationController : MonoBehaviour
{
	public static CommonAnimationController Instance;

	private Vector3 Vector3One;

	private Vector3 Vector3Zero;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void Object_Scale_Animation(Transform thisTransform, float SetDelay = 0f, bool useObjectScale = false)
	{
	}

	public void Popup_Open_Delay(Transform thisTransform, float SetDelay = 0.5f, Action<bool> callback = null)
	{
	}
}
