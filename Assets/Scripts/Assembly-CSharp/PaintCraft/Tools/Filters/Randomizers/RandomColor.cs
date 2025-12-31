using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filters.Randomizers
{
	[NodeMenuItem("Randomizers/RandomColor")]
	public class RandomColor : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
