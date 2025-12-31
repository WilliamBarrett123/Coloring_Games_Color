using System;

namespace NodeInspector
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Field)]
	public class OneWayAttribute : Attribute
	{
	}
}
