using System.Collections.Generic;

namespace SimplySVG
{
	public class DocumentParser
	{
		private SVGDocument currentDocument;

		private Stack<SVGElement> buildStack;

		private SVGElement element;

		private SVGElement target;

		public SVGDocument BeginDocument()
		{
			return null;
		}

		public void EndDocument()
		{
		}

		public bool BeginElement(string type)
		{
			return false;
		}

		public void EndElement()
		{
		}

		public bool AddAttribute(string attrName, string attrValue)
		{
			return false;
		}

		private void CheckStack()
		{
		}
	}
}
