using System.Collections.Generic;
using UnityEngine;

namespace SimplySVG
{
	public class UseElement : SVGElement, SVGStylable, SVGTransformable
	{
		protected GraphicalAttributes localGraphicalAttributes;

		protected TransformAttributes localTransformAttributes;

		public SVGElement surrogateForElement;

		private bool parsedWithoutErrors;

		public override bool AddAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		public bool AddUseAttribute(string attributeName, string attributeValue)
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

		public override bool Triangulate(CascadeContext parentCascadeContext, ImportSettings options, ref List<Vector3> meshVertices, ref List<int> meshTriangles, ref List<Color> meshVertexColors)
		{
			return false;
		}
	}
}
