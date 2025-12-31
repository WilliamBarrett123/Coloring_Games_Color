using System.Collections.Generic;
using UnityEngine;

namespace PaintCraft.Tools
{
	[CreateAssetMenu(menuName = "PaintCraft/Brush")]
	public class Brush : ScriptableObject
	{
		public List<IFilter> Filters;

		public IFilter StartFilter;

		public Vector2 MinSize;

		public Vector2 BaseSize;
	}
}
