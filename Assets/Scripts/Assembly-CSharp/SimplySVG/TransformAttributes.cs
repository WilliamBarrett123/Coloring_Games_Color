using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace SimplySVG
{
	public class TransformAttributes
	{
		private enum TransformCommand
		{
			none = 0,
			matrix = 1,
			translate = 2,
			rotate = 3,
			scale = 4,
			skewx = 5,
			skewy = 6
		}

		private List<Matrix> transforms;

		private Matrix _combinedTransform;

		private bool parsedWithoutErrors;

		private float parsedValue;

		private static Regex functionNameRegex;

		private static string functionNameString;

		private static Regex commandRegex;

		private static TransformCommand command;

		private static int paramsStartIndex;

		private static int paramsEndIndex;

		private static string paramsString;

		private static Regex paramsRegex;

		private static List<float> functionParameters;

		private static float number;

		private static Matrix matrix;

		private static float a;

		public Matrix combinedTransform
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public void Gather(TransformAttributes other)
		{
		}

		public bool AddAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		public static TransformAttributes CreateDefault()
		{
			return null;
		}

		private static bool ParseTransform(string data, ref List<Matrix> parsedMatrices)
		{
			return false;
		}
	}
}
