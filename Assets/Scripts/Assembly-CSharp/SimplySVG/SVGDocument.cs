using System.Collections.Generic;
using UnityEngine;

namespace SimplySVG
{
	public class SVGDocument
	{
		public SVGElement rootElement;

		public ImportSettings importSettings;

		private Dictionary<string, SVGElement> elementsById;

		private bool elementFound;

		private SVGElement element;

		public bool AddElementToIdIndex(SVGElement element)
		{
			return false;
		}

		public SVGElement GetElementById(string id)
		{
			return null;
		}

		public bool Triangulate(ImportSettings options, ref List<Vector3> meshVertices, ref List<int> meshTriangles, ref List<Color> meshVertexColors)
		{
			return false;
		}

		public string GetRootID()
		{
			return null;
		}
	}
}
