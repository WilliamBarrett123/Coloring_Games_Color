using NodeInspector;
using PaintCraft.Utils;
using UnityEngine;

namespace PaintCraft.Tools.Filters.ChangePoint
{
	[NodeMenuItem("ChangePoint/SetFixedAlpha")]
	public class SetFixedAlpha : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		[Range(0f, 1f)]
		public float Alpha;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
