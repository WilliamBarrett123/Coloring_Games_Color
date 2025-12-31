using NodeInspector;
using UnityEngine;

namespace PaintCraft.Tools.Filters.Randomizers
{
	[NodeMenuItem("Randomizers/RandomClippingMaskOffsetOnBegining")]
	public class RandomClippingMaskOnBegining : FilterWithNextNode
	{
		private Vector2 baseVector;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
