using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
	private Pixel[,] Pixels;

	private Camera Camera;

	private int ID;

	private Dictionary<Color, int> Colors;

	private List<ColorSwatch> ColorSwatches;

	private Dictionary<int, List<Pixel>> PixelGroups;

	private RaycastHit2D[] Hits;

	private ColorSwatch SelectedColorSwatch;

	private Texture2D Texture;

	private void Start()
	{
	}

	private void CreatePixelMap()
	{
	}

	private void CreateColorSwatches()
	{
	}

	private void DeselectAllColorSwatches()
	{
	}

	private void Update()
	{
	}

	private void SelectColorSwatch(ColorSwatch swatch)
	{
	}

	private bool CheckIfSelectedComplete()
	{
		return false;
	}
}
