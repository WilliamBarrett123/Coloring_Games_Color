using System;

namespace PaintCraft.Tools
{
	[Flags]
	public enum PointStatus
	{
		NotSet = 0,
		PositionSet = 2,
		Temporary = 4,
		ReadyToApply = 8,
		CopiedToCanvas = 0x10,
		NotCopiedToCanvas = 0xE
	}
}
