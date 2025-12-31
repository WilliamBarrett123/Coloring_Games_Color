using UnityEngine;

public class VibationController : Singleton<VibationController>
{
	public AndroidJavaClass unityPlayer;

	public AndroidJavaObject currentActivity;

	public AndroidJavaObject vibrator;

	[HideInInspector]
	public bool isSupportVibation;

	private long vibrateTime;

	private void Start()
	{
	}

	public void Vibrate()
	{
	}

	public void Vibrate(long milliseconds)
	{
	}

	public void Vibrate(long[] pattern, int repeat)
	{
	}

	public void vibrator_Cancel()
	{
	}

	private bool isAndroid()
	{
		return false;
	}

	public bool HasVibrator()
	{
		return false;
	}
}
