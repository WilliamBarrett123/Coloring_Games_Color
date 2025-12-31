using System.Collections.Generic;
using ClipperLib;
using Poly2Tri;
using UnityEngine;

namespace SimplySVG
{
	public static class TriangulationUtility
	{
		private static Clipper fillClipper;

		private static int pathsIncluded;

		private static bool clipSuccessful;

		private static bool hasOpenPaths;

		private static bool hasClosedPaths;

		private static ClipperOffset openStrokeOffsetter;

		private static Clipper closedShapeClipper;

		private static List<List<IntPoint>> clippedClosedShape;

		private static ClipperOffset closedStrokeOffsetter;

		private static List<List<IntPoint>> closedInterior;

		private static List<List<IntPoint>> closedExterior;

		private static bool closedStrokeClipSuccess;

		private static Clipper closedStrokeClipper;

		private static Clipper stencilClipper;

		private static Queue<PolyNode> recurseTo;

		private static Polygon polygon;

		private static Polygon hole;

		private static List<PolygonPoint> points;

		private static TriangulationPoint vertex;

		private static DelaunayTriangle triangle;

		private static int meshVerticesOffset;

		public static bool ClipFill(List<GraphicalElement.ContourPath> contourPaths, PolyFillType fillRule, out PolyTree fillTree)
		{
			fillTree = null;
			return false;
		}

		public static bool ClipStroke(List<GraphicalElement.ContourPath> contourPaths, PolyFillType fillRule, float strokeWidth, float miterLimit, out PolyTree openStrokeTree, out PolyTree closedStrokeTree)
		{
			openStrokeTree = null;
			closedStrokeTree = null;
			return false;
		}

		public static bool ClipStencil(PolyTree subject, PolyTree stencil, out PolyTree result)
		{
			result = null;
			return false;
		}

		public static bool TriangulatePolyTree(PolyTree polyTree, Color color, ref List<Vector3> meshVertices, ref List<int> meshTriangles, ref List<Color> meshVertexColors)
		{
			return false;
		}

		private static bool RecurseAndTriangulatePolyTree(PolyNode node, Color color, ref List<Vector3> meshVertices, ref List<int> meshTriangles, ref List<Color> meshVertexColors)
		{
			return false;
		}

		private static Polygon ConvertIntPointsToPolygon(List<IntPoint> path)
		{
			return null;
		}

		private static void AppendToMeshData(IList<DelaunayTriangle> triangles, Color color, ref List<Vector3> meshVertices, ref List<int> meshTriangles, ref List<Color> meshVertexColors)
		{
		}
	}
}
