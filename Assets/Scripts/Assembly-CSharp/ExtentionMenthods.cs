using System;
using System.Collections.Generic;
using UnityEngine;

public static class ExtentionMenthods
{
	public static class ThreadSafeRandom
	{
		[ThreadStatic]
		private static System.Random Local;

		public static System.Random ThisThreadsRandom => null;
	}

	private static RectTransform thisRect;

	public static bool OnWindowSpawned(this GameObject thisWindow)
	{
		return false;
	}

	public static bool OnWindowDepawned(this GameObject thisWindow)
	{
		return false;
	}

	public static void ResetRectTransform(this GameObject thisObject)
	{
	}

	public static void ResetRectTransformFB(this GameObject thisObject)
	{
	}

	public static int TryParseInt(this string Value, int defaultValueToReturn = 0)
	{
		return 0;
	}

	public static void Shuffle<T>(this IList<T> list)
	{
	}
}
