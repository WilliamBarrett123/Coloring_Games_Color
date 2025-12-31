using PaintCraft.Controllers;
using UnityEngine;

namespace PaintCraftPro.SimplySVG
{
	public class SimplySVGUtil
	{
		public static void GetTextures(TextAsset svgText, out Texture2D outlineTexture, out Texture2D regionTexture, int antialiasing, int regionMaxAlpha, FilterMode filterMode, CanvasController MyCanvas, bool IstapToFillMode = false)
		{
			outlineTexture = null;
			regionTexture = null;
		}

		public static void CreatePaintRegion(Texture2D outlineTexture, out Texture2D regionTexture, int antialiasing, int regionMaxAlpha, FilterMode filterMode, CanvasController MyCanvas, bool IstapToFillMode = false)
		{
			regionTexture = null;
		}

		private static Texture2D RenderGLToTexture(TextAsset svgText, Material material, int antialiasing, FilterMode filterMode)
		{
			return null;
		}

		private static void SetupSize(TextAsset svgText, out int width, out int height)
		{
			width = default(int);
			height = default(int);
		}

		private static void RenderMesh(int width, int height, Material material, Mesh mesh)
		{
		}
	}
}
