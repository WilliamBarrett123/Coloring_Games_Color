using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filters.ChangePoint
{
	[NodeMenuItem("ChangePoint/SetLastBasePointStatus")]
	public class SetLastBasePointStatus : FilterWithNextNode
	{
		public PointStatus PointStatus;

		[EnumFlags]
		public PointState PointState;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
