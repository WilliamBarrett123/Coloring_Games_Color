using System.Collections.Generic;

namespace SimplySVG
{
	public class RectElement : GraphicalElement
	{
		private float x;

		private float y;

		private float width;

		private float height;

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
