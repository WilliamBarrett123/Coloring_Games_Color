using System.Collections.Generic;
using NodeInspector;
using PaintCraft.Controllers;
using UnityEngine;

namespace PaintCraft.Tools.Filters
{
	[NodeMenuItem("Renderer/RenderSwatchWithPointMaterial")]
	public class RenderSwatchWithPointMaterial : FilterWithNextNode
	{
		private MeshPool meshPool;

		private Camera tempCamera;

		private LinkedListNode<Point> point;

		private Vector2 firstPointUV;

		private Vector3 pointPosition;

		private Material mat;

		private Mesh mesh;

		[SerializeField]
		private Material NormalMaterial;

		[SerializeField]
		private Material RegionMaterial;

		private Queue<Mesh> usedMeshes;

		private void OnEnable()
		{
		}

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
