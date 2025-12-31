using UnityEngine;

namespace PaintCraft.Utils
{
	public class GOUtil
	{
		public static T AddComponentIfNoExists<T>(GameObject parentObject) where T : Component
		{
			return null;
		}

		public static T CreateGameObject<T>(string name, GameObject parent, float zOffset) where T : Component
		{
			return null;
		}

		public static T CreateGameObject<T>(string name, GameObject parent) where T : Component
		{
			return null;
		}

		public static T CreateGameObject<T>(string name, GameObject parent, Vector3 localPosition) where T : Component
		{
			return null;
		}

		public static void ResetLocalPosition(GameObject go)
		{
		}

		public static void ResetLocalPosition(Transform t)
		{
		}

		public static T CreateComponentIfNoExists<T>(GameObject go) where T : Component
		{
			return null;
		}
	}
}
