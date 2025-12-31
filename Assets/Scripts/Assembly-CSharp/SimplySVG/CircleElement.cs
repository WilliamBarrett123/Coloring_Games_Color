using System.Collections.Generic;

namespace SimplySVG
{
	public class CircleElement : GraphicalElement
	{
		private float cx;

		private float cy;

		private float r;

		private bool parsedWithoutErrors;

		private List<ContourPath> contourPaths;

		private ContourPath contourPath;

		public override bool AddShapeAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		protected override List<ContourPath> BuildShape(ImportSettings options)
		{
			return null;
		}
	}
}
