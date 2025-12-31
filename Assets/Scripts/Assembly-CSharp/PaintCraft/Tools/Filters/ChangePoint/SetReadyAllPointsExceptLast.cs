using NodeInspector;

namespace PaintCraft.Tools.Filters.ChangePoint
{
	[NodeMenuItem("ChangePoint/SetReadyAllPointsExceptLast")]
	public class SetReadyAllPointsExceptLast : FilterWithNextNode
	{
		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
