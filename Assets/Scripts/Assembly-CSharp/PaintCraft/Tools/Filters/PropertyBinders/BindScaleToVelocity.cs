using NodeInspector;
using PaintCraft.Utils;

namespace PaintCraft.Tools.Filters.PropertyBinders
{
	[NodeMenuItem("PropertyBinders/BindScaleToVelocity")]
	public class BindScaleToVelocity : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public VelocityScaleProp Min;

		public VelocityScaleProp Max;

		private float pointVelocity;

		private float scaleDiff;

		private float velocityDiff;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
