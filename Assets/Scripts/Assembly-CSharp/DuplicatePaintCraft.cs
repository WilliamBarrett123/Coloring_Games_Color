using PaintCraft.Controllers;
using UnityEngine;
using UnityEngine.UI;

public class DuplicatePaintCraft : MonoBehaviour
{
	[SerializeField]
	private Image ImageObj;

	[SerializeField]
	private Image EmptyImage;

	private string DirName;

	private CanvasController MyCanvas;

	private void OnEnable()
	{
	}
}
