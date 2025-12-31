using NodeInspector;
using PaintCraft.Utils;
using UnityEngine;

namespace PaintCraft.Tools.Filters.MaterialFilter
{
	[NodeMenuItem("Material/SyncTextureRatioWithCanvas")]
	public class SyncTextureRatioWithCanvas : FilterWithNextNode
	{
		[EnumFlags]
		public PointType PointType;

		public TextureName TextureNameInShader;

		private string textureName;

		private Texture materialTexture;

		public float x;

		public float y;

		public override bool FilterBody(BrushContext brushLineContext)
		{
			return false;
		}
	}
}
