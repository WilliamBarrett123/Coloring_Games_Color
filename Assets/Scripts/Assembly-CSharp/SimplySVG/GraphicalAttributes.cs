using System;
using ClipperLib;
using UnityEngine;

namespace SimplySVG
{
	[Serializable]
	public class GraphicalAttributes
	{
		public float? opacity;

		public bool? useFill;

		public Color? fillColor;

		public float? fillOpacity;

		public bool? useStroke;

		public float? strokeWidth;

		public Color? strokeColor;

		public float? strokeOpacity;

		public float? strokeMiterLimit;

		public PolyFillType? fillRule;

		public string clipPath;

		public PolyFillType? clipRule;

		private bool parsedWithoutErrors;

		private float parsedValue;

		private bool result;

		private char[] sep1;

		private string[] attributes;

		private char[] sep2;

		private string[] nameValue;

		public void Gather(GraphicalAttributes other)
		{
		}

		public bool AddAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		public static GraphicalAttributes CreateDefault()
		{
			return null;
		}
	}
}
