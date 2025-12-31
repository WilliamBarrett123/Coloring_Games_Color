using UnityEngine;

public class ColorSwatch : MonoBehaviour
{
	private bool isSelected;

	private bool isCompleted;

	public Color SwatchColor;

	[SerializeField]
	private GameObject _idObject;

	[SerializeField]
	private GameObject _selectedCircle;

	public int ID { get; private set; }

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnNumberPressedEvent()
	{
	}

	public void SetData(int id, Color color)
	{
	}

	public void SetCompleted()
	{
	}

	public void SetSelected(bool selected)
	{
	}
}
