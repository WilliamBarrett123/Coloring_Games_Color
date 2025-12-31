using System.Collections.Generic;
using NodeInspector;

namespace PaintCraft.Tools.Filter.ChangePoint
{
	[NodeMenuItem("ChangePoint/RemoveAllTempPoints")]
	public class RemoveAllTempPoints : FilterWithNextNode
	{
		private LinkedListNode<Point> point;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
