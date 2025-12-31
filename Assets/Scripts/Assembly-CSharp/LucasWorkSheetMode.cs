using UnityEngine;

public class LucasWorkSheetMode : MonoBehaviour
{
	public static LucasWorkSheetMode Instance;

	private const float zValue = -100f;

	private GameObject currentGameMode;

	private GameObject SVGPrefab;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void StartGame()
	{
	}

	private void OnLoadComplete(AsyncOperation operation)
	{
	}

	public void OnDisable()
	{
	}

	public bool OnBackButton()
	{
		return false;
	}
}
