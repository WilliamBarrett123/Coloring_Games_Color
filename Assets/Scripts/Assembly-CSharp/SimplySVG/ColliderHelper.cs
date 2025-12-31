using UnityEngine;

namespace SimplySVG
{
	[RequireComponent(typeof(PolygonCollider2D))]
	public class ColliderHelper : MonoBehaviour
	{
		public CollisionShapeData collisionShapeData;

		public bool autoUpdateOnAwake;

		private PolygonCollider2D polygonCollider;

		public void UpdateColliderShape()
		{
		}

		private void Awake()
		{
		}
	}
}
