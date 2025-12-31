using ClipperLib;

namespace SimplySVG
{
	public class CascadeContext
	{
		public GraphicalAttributes graphicalAttributes;

		public TransformAttributes transformAttributes;

		public PolyTree clipStencil;

		private CascadeContext combinedContext;

		private SVGStylable stylableElement;

		private GraphicalAttributes elementLocalGraphicals;

		private SVGElement clipSVGElement;

		private ClipPathElement clipPathElement;

		private PolyTree localStencil;

		private PolyTree combined;

		public CascadeContext GatherElement(SVGElement element)
		{
			return null;
		}

		private void GatherDerivedData(CascadeContext combinedContext, SVGElement element)
		{
		}

		private void GatherClipStencil(CascadeContext combinedContext, SVGElement element)
		{
		}
	}
}
