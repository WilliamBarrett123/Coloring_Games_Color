using System;
using System.Collections.Generic;

namespace Jsondata
{
	[Serializable]
	public class Layer
	{
		public string name;

		public List<int> rect;

		public int parentIndex;

		public string color;
	}
}
