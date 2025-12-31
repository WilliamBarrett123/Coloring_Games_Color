using UnityEngine;

namespace PaintCraft.Utils
{
	public class MeshUtil
	{
		private static Vector2[] _uv2;

		private static Color[] _colors;

		private static Vector3[] _vertices;

		private static Vector3 _point;

		public static void UpdateMeshUV2(Mesh mesh, float swatchWidth, float swatchHeight, Vector2 swatchPosition, float rotation, float canvasWidth, float canvasHeight, Vector2 canvasPosition)
		{
		}

		public static void UpdateMeshUV3(Mesh mesh, Vector2 uv)
		{
		}

		private static void SetCoords(ref Vector2 vec, Vector2 position, float xOffset, float yOffset, float sinAlfa, float cosAlfa)
		{
		}

		public static GameObject CreatePlaneGameObject(float width, float height, string name)
		{
			return null;
		}

		public static Mesh CreatePlaneMesh(Vector2 size)
		{
			return null;
		}

		public static void ChangeMeshColor(Mesh mesh, Color color)
		{
		}

		public static void ChangeMeshSize(Mesh mesh, float width, float height)
		{
		}

		public static Mesh CreatePlaneMesh(float width, float height)
		{
			return null;
		}

		private static void SetRectVertexPositions(Vector3[] vertices, float width, float height)
		{
		}

		private static void SetRectVertexColors(Color[] colors, Color color)
		{
		}
	}
}
