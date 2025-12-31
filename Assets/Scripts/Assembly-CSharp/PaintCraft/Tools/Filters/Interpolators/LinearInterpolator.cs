using System.Collections.Generic;
using NodeInspector;
using UnityEngine;

namespace PaintCraft.Tools.Filters.Interpolators
{
	[NodeMenuItem("Interpolators/LinearInterpolator")]
	public class LinearInterpolator : FilterWithNextNode
	{
		public SpacingProperty Spacing;

		private float spacing;

		private LinkedListNode<Point> clone;

		private LinkedListNode<Point> lastCopiedToCanvasPoint;

		private LinkedListNode<Point> firstPointFromList;

		private static readonly List<LinkedListNode<Point>> _interpolatedPointsResult;

		private static float _f2_lenght;

		private static float _f2_sinAB;

		private static float _f2_cosAB;

		private static float _f2_u;

		private static float _f2_v;

		private static float _f2_distanceProjection;

		private static float _f2_closePoint;

		private static float _f2_farPoint;

		private static float _f2_resultPoint;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}

		public static List<LinkedListNode<Point>> GetInterpolatedPoints(float spacing, Point startPoint, LinkedListNode<Point> firstPointFromList)
		{
			return null;
		}

		protected override void FilterFinalizer(BrushContext brushLineContext)
		{
		}

		public static bool GetFirstPointAndStep(float distance, Vector2 previousPointPosition, Vector2 vectorStart, Vector2 vectorEnd, out float relativeFirstPoint, out float relativeStep)
		{
			relativeFirstPoint = default(float);
			relativeStep = default(float);
			return false;
		}
	}
}
