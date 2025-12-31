using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filters.Randomizers
{
	[NodeMenuItem("Randomizers/RandomHue")]
	public class RandomHue : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
