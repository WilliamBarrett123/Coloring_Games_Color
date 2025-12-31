using System;

namespace PaintCraft.Tools
{
	[Serializable]
	public class SpacingProperty : BrushFloatProperty
	{
		public float GetSpacingValue(BrushContext brushLineContext)
		{
			return 0f;
		}
	}
}
