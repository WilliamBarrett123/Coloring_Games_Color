using System;
using UnityEngine;

namespace PaintCraft.Canvas1
{
	[Serializable]
	public class SnapshotPool : MonoBehaviour
	{
		private RenderTexture cameraTargetTexture;

		private Texture2D snapshot;

		private SnapshotData[] snapshotHistory;

		private int historySize;

		private int snapshotOrderId;

		private int maxSnapshotId;

		public int UndoBackSize { get; private set; }

		public int RedoAheadSize { get; private set; }

		public void Init(int historySize, Vector2 renderTextureSize)
		{
		}

		public void ResetStatus(Vector2 renderTextureSize)
		{
		}

		public bool HasCurrentSnapshotData()
		{
			return false;
		}

		public SnapshotData GetCurrentSnapshotData()
		{
			return null;
		}

		public SnapshotData MakeSnapshot()
		{
			return null;
		}

		public bool HasFreeSnapshotSlot()
		{
			return false;
		}

		public void ReleaseFirstSnapshotSlot()
		{
		}

		public bool HasUndo()
		{
			return false;
		}

		public bool HasRedo()
		{
			return false;
		}

		public void Undo(SnapshotData snapshotData)
		{
		}

		public void Redo(SnapshotData snapshotData)
		{
		}

		private void IncrementLoopId()
		{
		}

		private void DecrementLoopId()
		{
		}
	}
}
