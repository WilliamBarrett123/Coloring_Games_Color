using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filters.Randomizers
{
	[NodeMenuItem("Randomizers/JitterScale")]
	public class JitterScale : FilterWithNextNode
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
