using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filters.Randomizers
{
	[NodeMenuItem("Randomizers/RandomScale")]
	public class RandomScale : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public float ScaleMax;

		public float ScaleMin;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
