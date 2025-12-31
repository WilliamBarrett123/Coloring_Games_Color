using System.Collections.Generic;
using PaintCraft.Tools;
using UnityEngine;

namespace PaintCraft.Controllers
{
	public class MeshPool : MonoBehaviour
	{
		private const int InitPoolSize = 100;

		private const int MeshFrameLifeTime = 1;

		private Dictionary<int, List<Mesh>> _fetchedMeshesByFrameId;

		private static MeshPool _instance;

		private Queue<Mesh> _meshPool;

		private static readonly object _lock;

		protected static bool applicationIsQuitting;

		private List<int> _keysToRemove;

		public static MeshPool Instance => null;

		public static bool Initialized()
		{
			return false;
		}

		private void FillInitialPool()
		{
		}

		public void OnApplicationQuit()
		{
		}

		public void Awake()
		{
		}

		private void Update()
		{
		}

		private void RelaseMeshes()
		{
		}

		public Mesh GetMesh(BrushContext brushLineContext, Point point, Vector2 firstPointUv)
		{
			return null;
		}
	}
}
