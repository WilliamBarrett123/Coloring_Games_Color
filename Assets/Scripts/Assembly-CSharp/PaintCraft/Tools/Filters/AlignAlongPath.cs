using System.Collections.Generic;
using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filters
{
	[NodeMenuItem("Align/AlignAlongPath")]
	public class AlignAlongPath : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public float AngleAdd;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}

		private void RotatePoints(LinkedListNode<Point> node)
		{
		}
	}
}
