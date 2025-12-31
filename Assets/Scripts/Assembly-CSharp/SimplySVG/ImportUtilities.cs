using System.Collections.Generic;
using System.Text.RegularExpressions;
using ClipperLib;
using Poly2Tri;
using UnityEngine;

namespace SimplySVG
{
	public static class ImportUtilities
	{
		private static Regex reg;

		private static Match match;

		public static char[] wps;

		public static Color HexToColor(string hex)
		{
			return default(Color);
		}

		public static bool ParseFloat(string s, out float f)
		{
			f = default(float);
			return false;
		}

		public static bool ParseIdFromURL(string s, out string id)
		{
			id = null;
			return false;
		}

		public static Vector3 ConvertToVector3(IntPoint point, bool useScaling = true)
		{
			return default(Vector3);
		}

		public static Vector3 ConvertToVector3(Point2D point)
		{
			return default(Vector3);
		}

		public static List<Vector3> ConvertToVector3List(IList<IntPoint> points, bool useScaling = true)
		{
			return null;
		}

		public static List<Vector3> ConvertToVector3List(IList<Point2D> points)
		{
			return null;
		}

		public static IntPoint ConvertToScaledClipperPoint(Vector2 point)
		{
			return default(IntPoint);
		}

		public static PolygonPoint ConvertToTriangulationPoint(IntPoint scaledPoint)
		{
			return null;
		}

		public static void DestroyChildren(Transform parent, bool destroyAssets = false)
		{
		}
	}
}
