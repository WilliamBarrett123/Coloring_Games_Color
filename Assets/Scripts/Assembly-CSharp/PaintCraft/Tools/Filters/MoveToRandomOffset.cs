using NodeInspector;
using PaintCraft.Utils;
using UnityEngine;

namespace PaintCraft.Tools.Filters
{
	[NodeMenuItem("Randomizers/MoveToRandomOffset")]
	public class MoveToRandomOffset : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		[Tooltip("Radius in pixels")]
		public float Radius;

		public bool MultiplyToBrushSize;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
