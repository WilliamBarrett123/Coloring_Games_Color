using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filters.PropertyBinders
{
	[NodeMenuItem("PropertyBinders/BindColorToDefaultCanvasColor")]
	public class BindColorToDefaultCanvasColor : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
