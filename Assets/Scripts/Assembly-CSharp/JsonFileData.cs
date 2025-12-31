using System;
using UnityEngine;

[Serializable]
public class JsonFileData
{
	public Color32 MyColor;

	public int DisplayNumber;

	public int SequenceNumber;

	public string SwapId;

	public Vector2 MyPos;

	public JsonFileData(Color32 _MyColor, int _DisplayNumber, int _SequenceNumber, Vector2 _MyPos, string _SwapId)
	{
	}
}
