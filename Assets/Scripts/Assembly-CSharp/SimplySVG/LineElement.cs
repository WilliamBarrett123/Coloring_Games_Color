using System.Collections.Generic;

namespace SimplySVG
{
	public class LineElement : GraphicalElement
	{
		private float x1;

		private float y1;

		private float x2;

		private float y2;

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
