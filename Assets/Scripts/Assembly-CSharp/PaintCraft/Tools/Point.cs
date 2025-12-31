using UnityEngine;

namespace PaintCraft.Tools
{
	public class Point
	{
		public Vector2 Position;

		public Vector2 Size;

		public Vector2 Offset;

		public float Velocity;

		public float Rotation;

		public float Scale;

		public float Time;

		public PointStatus Status;

		public Material Material;

		private int basePointId;

		public bool IsBasePoint;

		public PointColor PointColor;

		public int BasePointId
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool IsFirstBasePointFromInput => false;

		public void Reset()
		{
		}

		public void CopyFrom(Point anotherPoint)
		{
		}

		public void CopyAllExceptPosition(Point anotherPoint)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
