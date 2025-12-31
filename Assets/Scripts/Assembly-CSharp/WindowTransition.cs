using UnityEngine;
using UnityEngine.UI;

public class WindowTransition : MonoBehaviour
{
	[SerializeField]
	private GameObject WindowContent;

	[SerializeField]
	private Image imgBlackBG;

	[SerializeField]
	private bool doAnimateOnSpawn;

	[SerializeField]
	private bool doAnimateOnDespawn;

	[SerializeField]
	private bool doShowOpacityOnSpawn;

	[SerializeField]
	private bool doShowOpacityOnDespawn;

	[SerializeField]
	private bool RemoveOnDespawn;

	public void OnWindowSpawn()
	{
	}

	public void OnWindowDespawn()
	{
	}
}
