using System;
using System.Collections.Generic;
using NodeInspector;
using PaintCraft.Tools.Filter.ChangePoint;
using UnityEngine;

namespace PaintCraft.Tools.Filters.Interpolators
{
	[NodeMenuItem("Interpolators/SplineInterpolator")]
	public class SplineInterpolator : FilterWithNextNode
	{
		public SpacingProperty Spacing;

		[NonSerialized]
		private LinearInterpolator linearInterpolator;

		[NonSerialized]
		private IgnorePositionsCloseThanSpacing ignorePositionsCloseThanSpacing;

		[NonSerialized]
		private bool initialized;

		private LinkedListNode<Point> P1;

		private LinkedListNode<Point> P2;

		private LinkedListNode<Point> P3;

		private LinkedListNode<Point> P4;

		private int numberOfBasePoints;

		private float diffX;

		private float diffY;

		private float maxD;

		private float step;

		private Vector2 diff;

		private float t0;

		private float t1;

		private float t2;

		private float t3;

		private void InitIfRequired()
		{
		}

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}

		private void ApplyLinearInterpolation(BrushContext brushLineContext)
		{
		}

		protected override void FilterFinalizer(BrushContext brushLineContext)
		{
		}

		private void HandleOnePoint(BrushContext brushLineContext, bool drawEnded)
		{
		}

		private void AddBaseCloneToPointsEnd(LinkedListNode<Point> point, BrushContext brushLineContext, bool isTempPoint)
		{
		}

		private void HandleTwoPoints(BrushContext brushLineContext, bool drawEnded)
		{
		}

		private void HandleThreePoints(BrushContext brushLineContext, bool drawEnded)
		{
		}

		private void HandleFourPoints(BrushContext brushLineContext, bool drawEnded)
		{
		}

		private void DrawP3P4TempOrReadysegment(BrushContext brushLineContext, bool drawEnded)
		{
		}

		private void AddInterpolatedPoint(Point _p0, Point _p1, Point _p2, Point _p3, float t, BrushContext brushLineContext, bool isTempPoint)
		{
		}

		private void SetupBrushPoints(BrushContext brushLineContext)
		{
		}
	}
}
