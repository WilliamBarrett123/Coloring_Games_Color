using UnityEngine;

public class Pixel : MonoBehaviour
{
	private Color PixelColor;

	private SpriteRenderer Background;

	private SpriteRenderer Border;

	public int ID { get; private set; }

	public bool IsFilledIn => false;

	private void Awake()
	{
	}

	public void SetData(Color color, int colorID)
	{
	}

	public void SetSelected(bool selected)
	{
	}
}
