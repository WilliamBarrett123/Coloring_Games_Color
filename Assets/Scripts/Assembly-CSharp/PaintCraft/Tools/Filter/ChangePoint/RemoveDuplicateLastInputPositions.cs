using NodeInspector;

namespace PaintCraft.Tools.Filter.ChangePoint
{
	[NodeMenuItem("ChangePoint/RemoveDuplicateLastInputPositions")]
	public class RemoveDuplicateLastInputPositions : FilterWithNextNode
	{
		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
