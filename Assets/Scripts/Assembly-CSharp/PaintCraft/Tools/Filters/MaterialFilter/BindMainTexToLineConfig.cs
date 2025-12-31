using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filters.MaterialFilter
{
	[NodeMenuItem("Material/BindMainTexToLineConfig")]
	public class BindMainTexToLineConfig : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
