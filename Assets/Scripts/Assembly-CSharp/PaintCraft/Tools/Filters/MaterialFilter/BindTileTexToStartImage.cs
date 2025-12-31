using System.Collections.Generic;
using NodeInspector;
using UnityEngine;

namespace PaintCraft.Tools.Filters.MaterialFilter
{
	[NodeMenuItem("Material/BindTileTexToStartImage")]
	public class BindTileTexToStartImage : FilterWithNextNode
	{
		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}

		private void SetTextureParameters(LinkedListNode<Point> nodePoint, Texture2D texture)
		{
		}
	}
}
