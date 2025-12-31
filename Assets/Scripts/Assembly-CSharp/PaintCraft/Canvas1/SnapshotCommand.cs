namespace PaintCraft.Canvas1
{
	public class SnapshotCommand : ICanvasCommand
	{
		private UndoManager undoManager;

		private SnapshotData stateBefore;

		private SnapshotData stateAfter;

		public SnapshotCommand(UndoManager undoManager)
		{
		}

		public void BeforeCommand()
		{
		}

		public void AfterCommand()
		{
		}

		public void Undo()
		{
		}

		public void Redo()
		{
		}
	}
}
