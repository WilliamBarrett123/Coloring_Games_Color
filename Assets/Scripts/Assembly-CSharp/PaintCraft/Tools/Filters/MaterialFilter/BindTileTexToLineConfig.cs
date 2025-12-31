using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filters.MaterialFilter
{
	[NodeMenuItem("Material/BindTileTexToLineConfig")]
	public class BindTileTexToLineConfig : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
