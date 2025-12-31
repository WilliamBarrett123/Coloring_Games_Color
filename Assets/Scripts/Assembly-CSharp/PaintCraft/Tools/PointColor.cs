using System;
using UnityEngine;

namespace PaintCraft.Tools
{
	[Serializable]
	public class PointColor
	{
		[SerializeField]
		private float _alpha;

		[SerializeField]
		private float _r;

		[SerializeField]
		private float _g;

		[SerializeField]
		private float _b;

		private float _h;

		private float _s;

		private float _v;

		public static PointColor White => null;

		public Color Color
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public float Alpha
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float R
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float G
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float B
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float H
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float S
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float V
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private PointColor()
		{
		}

		private void UpdateRGBBaseOnHSV()
		{
		}

		private void UpdateHSVBaseOnRGB()
		{
		}

		public void CopyFrom(PointColor anotherColor)
		{
		}

		public void SetSelfWhite()
		{
		}
	}
}
