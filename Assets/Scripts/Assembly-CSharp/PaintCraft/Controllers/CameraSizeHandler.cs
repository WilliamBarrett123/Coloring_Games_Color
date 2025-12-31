using System;
using System.Collections.Generic;
using PaintCraft.Utils;
using UnityEngine;

namespace PaintCraft.Controllers
{
	[Serializable]
	public class CameraSizeHandler
	{
		public static CameraSizeHandler Instance;

		public CameraOrientation Orientation;

		public Color BackgroundColor;

		public Rect ViewPortRect;

		public RectOffset ViewPortOffset;

		public Vector2 CanvasMargin;

		public float MaxSpeed;

		private CanvasController canvas;

		private bool enabled;

		private float aspectRatio;

		private Camera camera;

		private static Dictionary<CameraOrientation, Quaternion> rotationByOrientation;

		private Vector3 cameraMoveVector;

		private Vector3 startPosition;

		private float easeTime;

		public float MovementTime;

		public TweenType MovementType;

		public void Init(Camera camera, CanvasController canvas)
		{
		}

		public void ResetSize()
		{
		}

		public void SetTest()
		{
		}

		public void SetupCameraParameters()
		{
		}

		private void SetupCameraViewPort(float Value = 0f, float width = 0.8f, float Size = 330f)
		{
		}

		public void setUpScreenCameraSize()
		{
		}

		public void LateUpdate()
		{
		}

		public void SetCameraNewOrthoSize(float newSize)
		{
		}

		public void ForceDisableMove()
		{
		}

		public void CheckBounds()
		{
		}
	}
}
