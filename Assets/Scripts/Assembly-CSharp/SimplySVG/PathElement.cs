using System;
using System.Collections.Generic;
using UnityEngine;

namespace SimplySVG
{
	public class PathElement : GraphicalElement
	{
		public delegate Vector2 MakePathPointDelegate(float t);

		[Serializable]
		public class SubPath
		{
			public bool closed;

			public List<PathComponent> path;
		}

		[Serializable]
		public class PathComponent
		{
			public enum SegmentType
			{
				line = 0,
				cubic = 1,
				quadratic = 2,
				arc = 3
			}

			public SegmentType segmentType;

			public Vector3 pos;

			public Vector3 startCurvePos;

			public Vector3 endCurvePos;

			public bool useStartCurvePos;

			public bool useEndCurvePos;

			public Vector2 arcRadius;

			public float arcRotation;

			public bool arcLarge;

			public bool arcSweep;

			public PathComponent(float x, float y, float startCurveX, float startCurveY, float endCurveX, float endCurveY)
			{
			}

			public PathComponent(float x, float y, float startCurveX, float startCurveY)
			{
			}

			public PathComponent(Vector3 penPos)
			{
			}

			public PathComponent(Vector2 position, Vector2 radius, float rotation, bool largeArc, bool sweep)
			{
			}

			public static PathComponent LineTo(float x, float y)
			{
				return null;
			}

			public void MirrorStartPointToEndpoint()
			{
			}

			public Vector3 GetMirroredCurveEndControlPoint()
			{
				return default(Vector3);
			}

			public Vector3 GetMirroredCurveStartControlPoint()
			{
				return default(Vector3);
			}
		}

		public List<SubPath> subPaths;

		private bool parsedWithoutErrors;

		private List<ContourPath> contourPaths;

		private ContourPath contourPath;

		private PathComponent pathComp;

		private PathComponent prevPathComp;

		private float x1;

		private float y1;

		private float x2;

		private float y2;

		private float rho;

		private float x1prim;

		private float y1prim;

		private float x1primsq;

		private float y1primsq;

		private float rx;

		private float ry;

		private float rscaler;

		private float rxsq;

		private float rysq;

		private float step2_sqrt;

		private float rscalersqrt;

		private float cxprim;

		private float cyprim;

		private float cx;

		private float cy;

		private float theta1;

		private float dtheta;

		private Vector2 p_0;

		private Vector2 p_1;

		private Vector2 p_2;

		private Vector2 p_3;

		private Vector2 B_t;

		private string separators;

		private Vector3 penPos;

		private List<char> separators2;

		private SubPath pathComponents;

		private char c;

		private LinkedList<string> coordinatesLinked;

		private LinkedListNode<string> node;

		private string orginal;

		private string[] separated;

		private string[] coordinates;

		private bool absolute;

		private PathComponent pc;

		private List<string> tokens;

		private int count;

		private string stest;

		private static Vector2 v;

		private static Vector2 v_v1;

		public override bool AddShapeAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		protected override List<ContourPath> BuildShape(ImportSettings options)
		{
			return null;
		}

		private bool ParseControlPoints(string data)
		{
			return false;
		}

		public static void DynamicallySubdivide(ImportSettings options, MakePathPointDelegate pointMaker, int depth, float t1, float t2, Vector2 v1, Vector2 v2, ref List<Vector2> path)
		{
		}
	}
}
