using UnityEngine;

public class ModifySize : MonoBehaviour
{
	[SerializeField]
	private bool Image;

	[SerializeField]
	private bool BG;

	[SerializeField]
	private bool IMg_Picture;

	private Vector2 Tall_image;

	private Vector2 Tall_BG;

	private Vector2 Tall_img_Picture;

	private Vector2 _image;

	private Vector2 _BG;

	private Vector2 _img_Picture;

	private Vector2 WaterArt_img_Picture;

	private Vector2 DrawingMode_img_Picture;

	[SerializeField]
	private RectTransform _rt;

	private void OnEnable()
	{
	}

	private void ResolutioNChange(Vector2 Size)
	{
	}

	private void OnDisable()
	{
	}
}
