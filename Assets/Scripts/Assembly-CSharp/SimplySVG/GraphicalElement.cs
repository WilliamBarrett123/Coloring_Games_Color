using System;
using System.Collections.Generic;
using ClipperLib;
using UnityEngine;

namespace SimplySVG
{
	[Serializable]
	public abstract class GraphicalElement : SVGElement, SVGStylable, SVGTransformable
	{
		private delegate void PolyTreeRecurse(PolyNode node);

		[Serializable]
		public class ContourPath
		{
			public bool closed;

			public List<Vector2> path;

			public List<IntPoint> clipperPath;

			public ContourPath(bool closed = false, List<Vector2> path = null)
			{
			}

			public void PopulateClipperPath()
			{
			}
		}

		public static readonly double clipperCoordinateScale;

		protected GraphicalAttributes localGraphicalAttributes;

		protected TransformAttributes localTransformAttributes;

		private List<ContourPath> contourPaths;

		public PolyTree stencilTree;

		public PolyTree fillTree;

		public PolyTree openStrokeTree;

		public PolyTree closedStrokeTree;

		private bool clipSuccess;

		private bool fillClipSuccess;

		private bool strokeClipSuccess;

		private CascadeContext cascadeContext;

		private Color fillColor;

		private Color strokeColor;

		private bool fillTriangulatedSuccess;

		private bool closedStrokeTriangulatedSuccess;

		private bool openStrokeTriangulatedSuccess;

		private PolyTreeRecurse recurse;

		private List<IntPoint> contour;

		public GraphicalElement()
		{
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

		public abstract bool AddShapeAttribute(string attributeName, string attributeValue);

		protected abstract List<ContourPath> BuildShape(ImportSettings options);

		protected bool BuildCountour(ImportSettings options)
		{
			return false;
		}

		public bool BuildStencil(CascadeContext cascadeContext, ImportSettings options)
		{
			return false;
		}

		public bool ClipShape(CascadeContext cascadeContext, ImportSettings options)
		{
			return false;
		}

		public override bool Triangulate(CascadeContext parentCascadeContext, ImportSettings options, ref List<Vector3> meshVertices, ref List<int> meshTriangles, ref List<Color> meshVertexColors)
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

		private void ApplyTransformation(PolyTree shapes, Matrix transformation)
		{
		}
	}
}
