using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filters
{
	[NodeMenuItem("PropertyBinders/BindColorToScale")]
	public class BindColorToScale : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public ChangeType ChangeType;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
