using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filters.Randomizers
{
	[NodeMenuItem("Randomizers/JitterPosition")]
	public class JitterPosition : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public float Offset;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
