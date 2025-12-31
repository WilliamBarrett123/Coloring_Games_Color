using System.Collections.Generic;
using NodeInspector;
using PaintCraft.Controllers;
using UnityEngine;
using UnityEngine.Rendering;

namespace PaintCraft.Tools.Filters
{
	[NodeMenuItem("Renderer/RenderSwatchWithPointMaterial(commandbuffer)")]
	public class RenderSwatchCB : FilterWithNextNode
	{
		private MeshPool meshPool;

		private CommandBuffer tempCB;

		private LinkedListNode<Point> point;

		private Vector2 firstPointUV;

		private Mesh mesh;

		private Matrix4x4 matrix;

		private int i;

		private int j;

		private Vector3 pointPosition;

		private void OnEnable()
		{
		}

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
