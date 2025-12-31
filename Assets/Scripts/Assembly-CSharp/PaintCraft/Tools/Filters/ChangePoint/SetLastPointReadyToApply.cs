using NodeInspector;

namespace PaintCraft.Tools.Filters.ChangePoint
{
	[NodeMenuItem("ChangePoint/SetLastPointReadyToApply")]
	public class SetLastPointReadyToApply : FilterWithNextNode
	{
		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
