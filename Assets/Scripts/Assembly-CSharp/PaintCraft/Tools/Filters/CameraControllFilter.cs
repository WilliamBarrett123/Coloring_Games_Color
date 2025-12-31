using System.Collections.Generic;
using NodeInspector;
using PaintCraft.Controllers;
using UnityEngine;

namespace PaintCraft.Tools.Filters
{
	[NodeMenuItem("Camera/CameraControllFilter")]
	public class CameraControllFilter : FilterWithNextNode
	{
		private struct WSPosition
		{
			public Vector2 worldPosition;

			public Vector2 screenPosition;
		}

		public float ScreenMagnitudeToCameraStepRatio;

		private Vector2 startPoint;

		private Vector2 startCamSize;

		private ScreenCameraController screenCamera;

		private Camera camera;

		private Point lastPoint;

		private Vector2 currentScreenDiff;

		private Vector2 originalScreenDiff;

		private Vector2 screenMoveDiff;

		private Dictionary<int, WSPosition> startPositions;

		private List<int> GetCommonPointsID(Dictionary<int, WSPosition> collection1, Dictionary<int, WSPosition> colleciton2)
		{
			return null;
		}

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}

		private void SetScreenPositionToWorldPosition(Vector2 worldPosition, Vector2 screenPosition, ScreenCameraController inputHandler)
		{
		}
	}
}
