using System;
using System.Collections.Generic;

namespace Jsondata
{
	[Serializable]
	public class RootObject
	{
		public DocumentSize documentSize;

		public List<Layer> layers;
	}
}
