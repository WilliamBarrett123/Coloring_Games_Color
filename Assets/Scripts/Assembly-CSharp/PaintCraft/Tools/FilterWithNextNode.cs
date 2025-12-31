using NodeInspector;

namespace PaintCraft.Tools
{
	public abstract class FilterWithNextNode : IFilter
	{
		[OneWay]
		public IFilter NextFilter;

		private bool runNextFilter;

		public override void Apply(BrushContext brushLineContext)
		{
		}

		public abstract bool FilterBody(BrushContext brushLineContext);

		protected virtual void FilterFinalizer(BrushContext brushLineContext)
		{
		}

		public void RunNextFilter(BrushContext brushContext)
		{
		}
	}
}
