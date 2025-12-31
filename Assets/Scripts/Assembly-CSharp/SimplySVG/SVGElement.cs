using System;
using System.Collections.Generic;
using UnityEngine;

namespace SimplySVG
{
	[Serializable]
	public abstract class SVGElement : Triangulatable
	{
		public string id;

		public SVGDocument ownerDocument;

		public SVGElement parent;

		public List<SVGElement> children;

		private bool parsedWithoutError;

		public SVGElement()
		{
		}

		public virtual bool AddAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		public void AddChild(SVGElement element)
		{
		}

		public virtual bool Triangulate(CascadeContext parentCascadeContext, ImportSettings options, ref List<Vector3> meshVertices, ref List<int> meshTriangles, ref List<Color> meshVertexColors)
		{
			return false;
		}
	}
}
