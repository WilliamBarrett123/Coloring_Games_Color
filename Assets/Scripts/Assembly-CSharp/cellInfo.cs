using UnityEngine;
using UnityEngine.UI;

public class cellInfo : MonoBehaviour
{
	[SerializeField]
	private Image _primaryObj;

	[SerializeField]
	private Image _secondaryObj;

	[SerializeField]
	private Text _idText;

	private bool _isFilled;

	private bool _isQuestion;

	private bool _isTextActive;

	private int pixelId_x;

	private int pixelId_y;

	private int cellColorId;

	public Color32 cellColor;

	private void OnEnable()
	{
	}

	private void OnColorSelected(Color color)
	{
	}

	public void FillBlock()
	{
	}

	private void OnDisable()
	{
	}

	private void OnNumberPressedEvent()
	{
	}

	private void OnOutlineHideEvent()
	{
	}

	private void OnHintEvent()
	{
	}

	public void UpdateCelldetails(int pixelId_x, int pixelId_y, Color32 cellColor, int cellColorId, bool isQuestion)
	{
	}
}
