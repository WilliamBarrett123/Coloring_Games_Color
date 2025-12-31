using UnityEngine;

public class ObjectScale : MonoBehaviour
{
	public Vector3 ExtraTallScreenScale;

	public Vector3 TallScreenScale;

	public Vector3 NormalTallScreenScale;

	public Vector3 NormalScreenScale;

	public Vector3 WideScreenScale;

	public Vector3 ExtraWideScreenScale;

	[SerializeField]
	private bool customScale;

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	private void UpdateResolution()
	{
	}
}
