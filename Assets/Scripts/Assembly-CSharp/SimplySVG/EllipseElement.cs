using System.Collections.Generic;
using UnityEngine;

namespace SimplySVG
{
	public class EllipseElement : GraphicalElement
	{
		private float cx;

		private float cy;

		private float rx;

		private float ry;

		private List<ContourPath> contourPaths;

		private ContourPath contourPath;

		private static List<Vector2> path;

		public override bool AddShapeAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		protected override List<ContourPath> BuildShape(ImportSettings options)
		{
			return null;
		}

		public static List<Vector2> MakeEllipsoidContourPoints(ImportSettings options, float cx, float cy, float rx, float ry, float angle = 0f)
		{
			return null;
		}
	}
}
