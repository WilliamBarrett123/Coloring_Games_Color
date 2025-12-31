using NodeInspector;

namespace PaintCraft.Tools.Filters.MaterialFilter
{
	[NodeMenuItem("Conditions/IsDefaultColorOpaque")]
	public class IsDefaultColorOpaque : IFilter
	{
		[OneWay]
		public IFilter Yes;

		[OneWay]
		public IFilter No;

		public override void Apply(BrushContext brushLineContext)
		{
		}
	}
}
