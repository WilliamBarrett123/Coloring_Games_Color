using NodeInspector;

namespace PaintCraft.Tools.Filter.ChangePoint
{
	[NodeMenuItem("ChangePoint/IgnorePositionsCloseThanSpacing")]
	public class IgnorePositionsCloseThanSpacing : FilterWithNextNode
	{
		public SpacingProperty Spacing;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
