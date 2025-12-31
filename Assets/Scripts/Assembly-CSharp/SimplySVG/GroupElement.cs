namespace SimplySVG
{
	public class GroupElement : SVGElement, SVGStylable, SVGTransformable
	{
		protected GraphicalAttributes localGraphicalAttributes;

		protected TransformAttributes localTransformAttributes;

		public override bool AddAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		public bool AddStyleAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		public bool AddTransformAttribute(string attributeName, string attributeValue)
		{
			return false;
		}

		public GraphicalAttributes GetLocalAttributes()
		{
			return null;
		}

		public TransformAttributes GetLocalTransformation()
		{
			return null;
		}
	}
}
