using UnityEngine;

public class ApplyOverlay : MonoBehaviour
{
	[SerializeField]
	private Color myOriginalColor;

	[Header("Overlay Settings")]
	private Color defaultColor;

	[SerializeField]
	private Texture2D myTexture;

	[SerializeField]
	private Material overlayMaterial;

	public bool isFilled;

	public void Init(Color _color, Texture2D recievedTexture)
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void OnFillColorEvent(Color recievedColor, FillType fillType, Color[,] recievedTexture, Color newColor, string patternName)
	{
	}
}
