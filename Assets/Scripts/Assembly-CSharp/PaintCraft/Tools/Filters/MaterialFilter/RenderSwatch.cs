using System;
using System.Collections.Generic;
using NodeInspector;
using PaintCraft.Controllers;
using UnityEngine;

namespace PaintCraft.Tools.Filters.MaterialFilter
{
	[Obsolete("please use RenderSwatchWithPointMaterial")]
	[NodeMenuItem("Renderer/RenderSwatch (Obsolete, use RenderSwatchWithPointMaterial)")]
	public class RenderSwatch : FilterWithNextNode
	{
		public Material NormalMaterial;

		public Material RegionMaterial;

		public Material Region1;

		private MeshPool meshPool;

		private LinkedListNode<Point> point;

		private Queue<Mesh> usedMeshes;

		private Mesh mesh;

		private Material mat;

		private Vector2 firstPointUV;

		private Vector3 pointPosition;

		public Material test;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
