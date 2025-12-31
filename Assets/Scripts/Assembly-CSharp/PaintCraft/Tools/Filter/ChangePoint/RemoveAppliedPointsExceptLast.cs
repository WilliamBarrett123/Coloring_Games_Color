using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filter.ChangePoint
{
	[NodeMenuItem("ChangePoint/RemoveAppliedPointsExceptLast")]
	public class RemoveAppliedPointsExceptLast : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
