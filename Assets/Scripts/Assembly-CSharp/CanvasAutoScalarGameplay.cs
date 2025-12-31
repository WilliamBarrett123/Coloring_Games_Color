using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasScaler))]
public class CanvasAutoScalarGameplay : MonoBehaviour
{
	public static CanvasAutoScalarGameplay Instance;

	private float screenDefaultAspect;

	public static Vector2 lastReferenceResolution;

	private float screenAspect;

	public static float currentCanvasScalerHeight;

	private CanvasScaler _canvasScaler;

	private bool StartUpdate;

	private float canvasHeight;

	private float oldAspect;

	private float aspectOnMinSize;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void UpdateCanvasScale()
	{
	}

	public Vector2 GetLastReference()
	{
		return default(Vector2);
	}
}
