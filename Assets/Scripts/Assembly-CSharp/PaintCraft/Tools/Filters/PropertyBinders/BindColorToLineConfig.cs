using NodeInspector;
using PaintCraft.Utils;
using UnityEngine;

namespace PaintCraft.Tools.Filters.PropertyBinders
{
	[NodeMenuItem("PropertyBinders/BindColorToLineConfig")]
	public class BindColorToLineConfig : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		private float _pressure;

		private float _tilt;

		private float Tilt;

		private Vector2 BrushCurrentSize;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
