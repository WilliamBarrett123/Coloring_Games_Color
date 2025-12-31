using System;
using UnityEngine;

namespace PaintCraft.Tools
{
	[Serializable]
	public class LineConfig : MonoBehaviour
	{
		public Brush Brush;

		public PointColor Color;

		public float Spacing;

		[Range(0f, 1f)]
		public float Scale;

		public Texture2D Texture;

		public string ModeType;

		public string SelectedMode;

		public bool IsHelpDone;

		public bool IsAnyHelpPending;

		public bool IsModeHelpDone;
	}
}
