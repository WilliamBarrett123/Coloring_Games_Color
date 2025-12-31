using System.Collections;
using System.Threading;
using PaintCraft.Controllers;
using UnityEngine;

namespace PaintCraftPro.SimplySVG
{
	public class TextureUtil
	{
		private class PointsRegion
		{
			public int direction;

			public int xLeft;

			public int xRight;

			public int y;

			public override string ToString()
			{
				return null;
			}
		}

		private static int k;

		private static string[] ColorsList;

		private static Color32 result;

		private static Color col;

		private static Color32 color;

		private static int _regionMaxAlpha;

		private static PointsRegion initial;

		private static Queue queue;

		private static PointsRegion pointsRegion;

		private static int originalXLeft;

		private static int originalXRigth;

		private static ThreadData_3 threadData_3;

		private static int pointX;

		private static int pointY;

		private static int textureWidth;

		private static int textureHeight;

		private static Color32[,] sourceColors;

		private static Color32 _useColor;

		private static Thread thread;

		private static PointsRegion newPointsRegion;

		private static int yy;

		private static bool prevPixelSeed;

		private static Color32 _col;

		private static Thread thread_1;

		private static Color32 GetNewColor1(string ColorString)
		{
			return default(Color32);
		}

		public static Texture2D CreatePaintRegions(Texture2D sourceTexture, int regionMaxAlpha, CanvasController MyCanvas, bool IsTaptofillmode)
		{
			return null;
		}

		private static Color IsExist(CanvasController MyCanvas, float x, float y)
		{
			return default(Color);
		}

		private static void FloodFillLineGetRegion(int pointX, int pointY, Color32[,] sourceColors, int textureWidth, int textureHeight, ref Color32 useColor)
		{
		}

		private static void ScanLeftPixelsForBound(Color32[,] sourceColors, ref PointsRegion pointsRegion)
		{
		}

		private static void ScanRightPixelsForBound(int workspaceWidth, Color32[,] sourceColors, ref PointsRegion pointsRegion)
		{
		}

		private static bool IsPointsRegionVisited(PointsRegion pointsRegion, ref Color32[,] colors)
		{
			return false;
		}

		private static void ScanUpBelowPixelsRegion(int xLeft, int xRight, int baseY, int maxY, int direction, ref Color32[,] colors, ref Queue queue)
		{
		}

		public static T[,] GetColor2DimArray<T>(T[] oneDimArray, int width, int height)
		{
			return null;
		}

		private static void Update1DimArrayFrom2Dim<T>(T[,] twoDimArray, T[] oneDimArray)
		{
		}
	}
}
