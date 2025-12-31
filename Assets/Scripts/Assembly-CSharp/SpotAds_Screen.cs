using UnityEngine;

public class SpotAds_Screen : MonoBehaviour
{
	public static SpotAds_Screen Instance;

	private GameObject CurrentActiveGame;

	[SerializeField]
	private GameObject selectedImage;

	[SerializeField]
	private GameObject btnDownload;

	[SerializeField]
	private GameObject btnGameObjectPanel;

	[SerializeField]
	private GameObject BigBaneerPanel;

	[SerializeField]
	private CanvasGroup CanvasBigBaneerPanel;

	[SerializeField]
	private string DownloadNowTxtID;

	[SerializeField]
	private string PlayNowTxtID;

	[SerializeField]
	private bool isParentSection;

	private string TextValue;

	private void Start()
	{
	}

	public void SetBannerImages()
	{
	}

	private void OnEnable()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	private void ManagePosition()
	{
	}

	private void BottomButtonActive(string gameName)
	{
	}

	private void delayLoadIW()
	{
	}

	public void onGameClick(GameObject thisGameObject)
	{
	}

	public void onDownloadOrPlayButtonClick(GameObject thisGameObject)
	{
	}

	private void OpenApplication()
	{
	}

	private void OnDisable()
	{
	}
}
