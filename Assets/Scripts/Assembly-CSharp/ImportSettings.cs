using UnityEngine;

public class ImportSettings : ScriptableObject
{
	public Object svgFile;

	public bool splitMeshesByLayers;

	public bool _splitCollidersByLayers;

	public float scale;

	public int maxSubdivisonDepth;

	public float minSubdivisionDistanceDelta;

	public Vector2 pivot;

	public bool SplitCollidersByLayers => false;
}
