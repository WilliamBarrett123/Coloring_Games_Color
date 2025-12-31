namespace PaintCraft.Canvas1
{
	public interface ICanvasCommand
	{
		void BeforeCommand();

		void AfterCommand();

		void Undo();

		void Redo();
	}
}
