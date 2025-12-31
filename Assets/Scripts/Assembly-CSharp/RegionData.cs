using System;
using UnityEngine;

[Serializable]
public class RegionData
{
	public Color32 FillColor;

	public Color32 backcolor;

	public int id;

	public string ColorModeType;

	public string ColorName;

	public RegionData(Color32 _FillColor, Color32 _backcolor, int _id, string _ColorModeType, string _ColorName)
	{
	}
}
