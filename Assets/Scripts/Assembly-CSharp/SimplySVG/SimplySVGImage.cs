using UnityEngine;
using UnityEngine.UI;

namespace SimplySVG
{
	[DisallowMultipleComponent]
	[AddComponentMenu("UI/SimplySVG Image")]
	public class SimplySVGImage : MaskableGraphic, ILayoutElement, ICanvasRaycastFilter
	{
		public Mesh graphicMesh;

		public bool preserveAspectRatio;

		public bool useComplexHitCheck;

		public float flexibleHeight => 0f;

		public float flexibleWidth => 0f;

		public int layoutPriority => 0;

		public float minHeight => 0f;

		public float minWidth => 0f;

		public float preferredHeight => 0f;

		public float preferredWidth => 0f;

		public void CalculateLayoutInputHorizontal()
		{
		}

		public void CalculateLayoutInputVertical()
		{
		}

		public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
		{
			return false;
		}

		protected override void OnEnable()
		{
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
		}

		public void UpdateMaterialProperties()
		{
		}

		private void Update()
		{
		}
	}
}
