using System.Collections.Generic;
using ClipperLib;
using UnityEngine;

namespace SimplySVG
{
	public class ClipPathElement : SVGElement, SVGStylable, SVGTransformable
	{
		private delegate void RecurseSVGElements(SVGElement node, CascadeContext parentCascadeContext);

		private GraphicalAttributes localGraphicalAttributes;

		private TransformAttributes localTransformAttributes;

		protected PolyTree stencil;

		private Clipper stencilClipper;

		private RecurseSVGElements recurse;

		private CascadeContext cascadeContext;

		private GraphicalElement shapeElement;

		private UseElement useElement;

		public PolyTree GetStencil(CascadeContext userCascadeContext)
		{
			return null;
		}

		public override bool Triangulate(CascadeContext parentCascadeContext, ImportSettings options, ref List<Vector3> meshVertices, ref List<int> meshTriangles, ref List<Color> meshVertexColors)
		{
			return false;
		}

		public override bool AddAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		public bool AddStyleAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		public bool AddTransformAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		public GraphicalAttributes GetLocalAttributes()
		{
			return null;
		}

		public TransformAttributes GetLocalTransformation()
		{
			return null;
		}
	}
}
