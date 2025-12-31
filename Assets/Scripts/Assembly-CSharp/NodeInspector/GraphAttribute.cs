using System;

namespace NodeInspector
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public class GraphAttribute : Attribute
	{
		public string StartNode;

		public GraphAttribute()
		{
		}

		public GraphAttribute(string StartNode)
		{
		}
	}
}
