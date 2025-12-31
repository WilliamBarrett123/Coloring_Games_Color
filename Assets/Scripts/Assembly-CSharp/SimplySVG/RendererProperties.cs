using UnityEngine;

namespace SimplySVG
{
	[ExecuteInEditMode]
	public class RendererProperties : MonoBehaviour
	{
		private Renderer render;

		public int layerId;

		public int order;

		public void SetRenderLayer(int newLayerId)
		{
		}

		public void SetRenderOrder(int order)
		{
		}

		private static bool CheckLayerId(int layerId)
		{
			return false;
		}

		public void Save()
		{
		}

		public void OnEnable()
		{
		}

		public Renderer GetTargetRenderer()
		{
			return null;
		}
	}
}
