using System.Collections.Generic;
using PaintCraft.Tools;
using UnityEngine;

namespace PaintCraft.Utils
{
	public static class MaterialCache
	{
		private const int materialCacheSize = 5;

		private static Dictionary<int, Material> materialCache;

		private static Queue<int> materialAddOrder;

		public static Material GetMaterial(BrushContext brushLineContext, Material normalMaterial, Material regionMaterial)
		{
			return null;
		}

		private static Material GetCachedMaterial(BrushContext brushContext, Material parentMaterial, Texture regionTexture = null)
		{
			return null;
		}
	}
}
