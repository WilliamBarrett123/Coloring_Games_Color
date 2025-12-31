using System.Collections.Generic;
using NodeInspector;

namespace PaintCraft.Tools.Filters
{
	[NodeMenuItem("Predefined Regions/FloodFillRegion")]
	public class FloodFillFilter : FilterWithNextNode
	{
		private LinkedListNode<Point> node;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
