using System;
using System.Collections.Generic;
using PaintCraft.Controllers;
using UnityEngine;

namespace PaintCraft.Tools
{
	public class BrushContext
	{
		private static Queue<LinkedListNode<Point>> PointPool;

		public Vector2 FirstPointPixelPosition;

		public Vector2 FirstPointUVPosition;

		public Vector2 ClippingMaskOffset;

		public bool IsFirstPointInLine;

		public bool IsLastPointInLine;

		public bool IspatternMode;

		private float pointTime;

		private float previousPointTime;

		private float timeDiff;

		private Vector2 previouPointPosition;

		private int pointId;

		private bool firstPointSetup;

		public CanvasController Canvas { get; private set; }

		public Brush Brush => null;

		public LineConfig LineConfig { get; private set; }

		public LinkedList<Point> Points { get; private set; }

		public LinkedList<Point> BasePoints { get; private set; }

		public Material Material { get; private set; }

		public MyInputController SourceInputHandler { get; private set; }

		public bool IsFinalAcrossAllTouches => false;

		public BrushContext(CanvasController canvas, LineConfig lineConfig, MyInputController sourceInputHandler)
		{
		}

		public LinkedListNode<Point> GetLastBasePointNormalClone()
		{
			return null;
		}

		public LinkedListNode<Point> GetFirstBasePointNormalClone()
		{
			return null;
		}

		public static LinkedListNode<Point> GetNormalCloneFromBasePoint(LinkedListNode<Point> basePoint)
		{
			return null;
		}

		public static LinkedListNode<Point> GetPointNode()
		{
			return null;
		}

		private bool IsDistanceBetweenLastTwoBasePointLessThan(float distance)
		{
			return false;
		}

		public bool RemoveLastBasePointIfDistanceToPreviousBasePointLessThan(float distance)
		{
			return false;
		}

		public void RemoveLastNodePointAndReturnToPull()
		{
		}

		public void RemoveLastBaseNodePointAndReturnToPull()
		{
		}

		public void RemoveFirstNodePointAndReturnToPull()
		{
		}

		public void RemoveFirstBaseNodePointAndReturnToPull()
		{
		}

		public void RemoveAllAppliedToCanvasPointsExceptLast()
		{
		}

		public void RemoveAllTempPoints()
		{
		}

		public void RemoveAllBasePointsExceptLast(int numberOfPointsToLeave)
		{
		}

		private void Reset()
		{
		}

		private void ClearPointList(LinkedList<Point> list)
		{
		}

		private static void ReleasePointNode(LinkedListNode<Point> node)
		{
		}

		public override string ToString()
		{
			return null;
		}

		public void ResetBrushContext()
		{
		}

		public void AddPoint(Vector2 worldPoint)
		{
		}

		public void ApplyFilters(bool lastPoint, bool IspatternMode = false)
		{
		}

		public void ForEachUncopiedToCanvasPoint(PointType pointType, Action<Point> action)
		{
		}

		private static void IterateNodePoint(LinkedListNode<Point> nodePoint, PointStatus pointStatus, Action<Point> action)
		{
		}
	}
}
