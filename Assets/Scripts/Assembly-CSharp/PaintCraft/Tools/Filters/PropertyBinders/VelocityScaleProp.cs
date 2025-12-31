using System;
using UnityEngine;

namespace PaintCraft.Tools.Filters.PropertyBinders
{
	[Serializable]
	public class VelocityScaleProp
	{
		[Tooltip("scale of the swatch (like 0.5 = 50% of original size")]
		public float Scale;

		[Tooltip("Velocity (Pixels per Seconds)")]
		public float Velocity;
	}
}
