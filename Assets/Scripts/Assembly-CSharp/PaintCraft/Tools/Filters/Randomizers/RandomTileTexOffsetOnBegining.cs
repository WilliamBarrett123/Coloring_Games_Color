using NodeInspector;
using PaintCraft.Utils;
using UnityEngine;

namespace PaintCraft.Tools.Filters.Randomizers
{
	[NodeMenuItem("Material/RandomTileTexOffsetOnBegining")]
	public class RandomTileTexOffsetOnBegining : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		private Vector2 offset;

		public float X;

		public float Y;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
