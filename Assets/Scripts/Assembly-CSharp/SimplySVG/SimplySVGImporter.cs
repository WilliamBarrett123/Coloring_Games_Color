using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Xml;
using PaintCraft.Controllers;
using UnityEngine;

namespace SimplySVG
{
	public class SimplySVGImporter
	{
		[CompilerGenerated]
		private sealed class _003Cmethod_update_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SimplySVGImporter _003C_003E4__this;

			public SimplySVGImporter importer;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003Cmethod_update_003Ed__20(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003Ctest_1_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SimplySVGImporter _003C_003E4__this;

			public Material material;

			public int antialiasing;

			public FilterMode filterMode;

			public int width;

			public int height;

			public SimplySVGImporter importer;

			public CanvasController MyCanvas;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003Ctest_1_003Ed__21(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public string name;

		public ImportSettings importSettings;

		private UnityEngine.Object svgFile;

		public SVGDocument document;

		public List<SVGDocument> svgDocumentLayers;

		public string svgData;

		public Mesh mesh;

		public List<Mesh> meshLayers;

		public List<string> names;

		public CollisionShapeData collisionShapeData;

		public List<CollisionShapeData> collisionShapeDataLayers;

		public string errors;

		private Dictionary<string, List<int>> unsupportedElements;

		private string type;

		private bool elementIsEmpty;

		private bool elementRecognized;

		private string attributeName;

		private string value;

		public bool isDoneLoding;

		private Mesh m;

		private CollisionShapeData csd;

		private Mesh mesh_1;

		private static CollisionShapeData collisionData;

		public SimplySVGImporter(string svgData, string name, ImportSettings settings = null)
		{
		}

		[IteratorStateMachine(typeof(_003Cmethod_update_003Ed__20))]
		public IEnumerator method_update(SimplySVGImporter importer)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003Ctest_1_003Ed__21))]
		public IEnumerator test_1(Material material, int antialiasing, FilterMode filterMode, int width, int height, SimplySVGImporter importer, CanvasController MyCanvas)
		{
			return null;
		}

		public Texture2D test_method(Material material, int antialiasing, FilterMode filterMode, int width, int height, SimplySVGImporter importer, CanvasController MyCanvas)
		{
			return null;
		}

		public void Import()
		{
		}

		private void ShowUnsupportedFeatureIfNeeded()
		{
		}

		public void WarnAboutUnsupportedFeature(string featureDescription, XmlReader reader = null)
		{
		}

		public bool Build()
		{
			return false;
		}

		public bool BuildMeshFromDocument(SVGDocument document, out Mesh mesh, bool moveByPivot)
		{
			mesh = null;
			return false;
		}

		public bool MainThreadCode(List<Vector3> vertices, List<int> triangles, Color32[] colors32, List<Vector2> uv, bool moveByPivot, Vector3 shiftedMin, Vector3 shiftedMax, Vector3 dim, Vector3 min, Vector3 max)
		{
			return false;
		}
	}
}
