using NodeInspector;

namespace PaintCraft.Tools.Filters.ChangePoint
{
	[NodeMenuItem("ChangePoint/DrawFirstPoint")]
	public class DrawFirstPoint : FilterWithNextNode
	{
		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
