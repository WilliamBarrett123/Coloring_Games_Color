using System.Collections.Generic;
using UnityEngine;

namespace SimplySVG
{
	public class PolylineElement : GraphicalElement
	{
		private List<Vector2> points;

		private bool parsedWithoutErrors;

		private List<ContourPath> contourPaths;

		private List<char> separators;

		private string[] coordinates;

		private Vector2 point;

		public override bool AddShapeAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		protected override List<ContourPath> BuildShape(ImportSettings options)
		{
			return null;
		}

		private bool ParsePoints(string data)
		{
			return false;
		}
	}
}
