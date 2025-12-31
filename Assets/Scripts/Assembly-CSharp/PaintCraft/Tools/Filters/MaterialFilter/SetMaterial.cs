using NodeInspector;
using PaintCraft.Utils;
using UnityEngine;

namespace PaintCraft.Tools.Filters.MaterialFilter
{
	[NodeMenuItem("Material/SetMaterial")]
	public class SetMaterial : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public Material Material;

		private Material _material;

		private Vector2 NewSize;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
