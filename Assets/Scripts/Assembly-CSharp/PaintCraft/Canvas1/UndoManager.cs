using System.Collections.Generic;
using PaintCraft.Controllers;
using UnityEngine;

namespace PaintCraft.Canvas1
{
	public class UndoManager
	{
		public LinkedList<ICanvasCommand> commandHistory;

		public LinkedListNode<ICanvasCommand> activeNode;

		public SnapshotPool SnapshotPool { get; private set; }

		public UndoManager(CanvasController canvas, int snapshotSize)
		{
		}

		public void Reinit(Vector2 renderTextureSize)
		{
		}

		public void ResetHistory()
		{
		}

		public void AddNewCommandToHistory(ICanvasCommand canvasCommand)
		{
		}

		public void Undo()
		{
		}

		public bool HasUndo()
		{
			return false;
		}

		public void RemoveFirstSnapshotFromHistory()
		{
		}

		public void RemoveAllSnapshotAfterActive()
		{
		}
	}
}
