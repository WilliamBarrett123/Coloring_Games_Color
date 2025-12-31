using System;
using UnityEngine;

namespace PaintCraft.Controllers
{
	[RequireComponent(typeof(Camera))]
	public class CanvasCameraController : MonoBehaviour
	{
		[SerializeField]
		public Texture2D BlackTexture;

		[SerializeField]
		public Texture2D Whitetexture;

		[NonSerialized]
		public bool Initialized;

		private CanvasController canvasCtrl;

		private Action onClearDone;

		public Camera Camera { get; private set; }

		public void Init(CanvasController canvas)
		{
		}

		public void SetNewSize()
		{
		}

		public void ClearRenderTexture(Action onClearDone)
		{
		}

		private void clearTexture()
		{
		}

		private void ClearCanvasBGTexture()
		{
		}
	}
}
