using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filters.Randomizers
{
	[NodeMenuItem("Randomizers/RandomRotation")]
	public class RandomRotation : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public float MinAngle;

		public float MaxAngle;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
