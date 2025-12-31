using System;
using NodeInspector;
using PaintCraft.Utils;
using UnityEngine;

namespace PaintCraft.Tools.Filters.PropertyBinders
{
	[NodeMenuItem("PropertyBinders/BindHueOffsetToVelocity")]
	public class BindHueOffsetToVelocity : FilterWithNextNode
	{
		[Serializable]
		public class VelocityHueProp
		{
			public float Hue;

			[Tooltip("Velocity (Pixels per Seconds)")]
			public float Velocity;
		}

		[EnumFlags]
		public PointType PointType;

		public VelocityHueProp Min;

		public VelocityHueProp Max;

		private float newHue;

		private float pointVelocity;

		private float hueDiff;

		private float velocityDiff;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
