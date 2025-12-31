using System;

namespace PaintCraft.Tools.Filters.ChangePoint
{
	[Flags]
	public enum PointState
	{
		FirstPoint = 1,
		MiddlePoints = 2,
		LastPoint = 4
	}
}
