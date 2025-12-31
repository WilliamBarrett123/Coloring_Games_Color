using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Linq;
using PaintCraft.Canvas1;
using PaintCraft.Tools;
using SimplySVG;
using UnityEngine;

namespace PaintCraft.Controllers
{
	public class CanvasController : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass67_0
		{
			public CanvasController _003C_003E4__this;

			public SimplySVGImporter importer;

			internal bool _003CRenderGLToTexture_1_003Eb__0()
			{
				return false;
			}

			internal bool _003CRenderGLToTexture_1_003Eb__1()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CCallLevelCompleteAnimation_003Ed__116 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CanvasController _003C_003E4__this;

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
			public _003CCallLevelCompleteAnimation_003Ed__116(int _003C_003E1__state)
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
		private sealed class _003CRenderGLToTexture_1_003Ed__67 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CanvasController _003C_003E4__this;

			public TextAsset svgText;

			private _003C_003Ec__DisplayClass67_0 _003C_003E8__1;

			public int antialiasing;

			public Material material;

			public FilterMode filterMode;

			private int _003Cwidth_003E5__2;

			private int _003Cheight_003E5__3;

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
			public _003CRenderGLToTexture_1_003Ed__67(int _003C_003E1__state)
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
		private sealed class _003CSetPatternForWaterWow_003Ed__69 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CanvasController _003C_003E4__this;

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
			public _003CSetPatternForWaterWow_003Ed__69(int _003C_003E1__state)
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
		private sealed class _003CSetTexturedata_003Ed__58 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CanvasController _003C_003E4__this;

			public string ModeType;

			private bool _003Cistaptofillmode_003E5__2;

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
			public _003CSetTexturedata_003Ed__58(int _003C_003E1__state)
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
		private sealed class _003CTestDoSaveChangesToDisk_003Ed__118 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CanvasController _003C_003E4__this;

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
			public _003CTestDoSaveChangesToDisk_003Ed__118(int _003C_003E1__state)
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

		public Texture2D OutlineTexture;

		public Texture2D RegionTexture;

		public float Width;

		public float Height;

		[HideInInspector]
		public BackLayerController BackLayerController;

		[HideInInspector]
		public OutlineLayerController OutlineLayerController;

		public CanvasCameraController CanvasCameraController;

		public ScreenCameraController screenCameraController;

		public float BrushOffset;

		public int BrushLayerId;

		public int TempRenderLayerId;

		public Color DefaultBGColor;

		public float OutlineLayerOffset;

		public float BackLayerOffset;

		public LineConfig LineConfig;

		public Bounds inputBounds;

		public string SelectedImageName;

		public int InputTresholdMargin;

		public UndoManager UndoManager;

		public int HistorySize;

		public float CamMaxZoomInPercent;

		public TextAsset SVGAsset;

		public int SvgAntiAliasing;

		public int RegionMaxAlpha;

		public FilterMode FilterMode;

		public Transform Pattern_Bg;

		public Transform MyCanvas;

		public Transform SelectedEraser;

		[SerializeField]
		private GameObject Template;

		[SerializeField]
		private GameObject mask;

		public GameObject MyObj;

		public List<int> NumberToDisplayList;

		private string numericModeData_XML_Name;

		private XDocument xdoc_NumericModeImageData;

		public List<JsonFileData> MyjsonFileDataList;

		public Transform SelectedParticle;

		private bool IsPositiveWordCalled;

		[SerializeField]
		private Brush patternbrush;

		public bool IsRubbyAnimStart;

		public float StickerSize;

		public float f1;

		public float f2;

		public List<RegionData> regionDataList;

		public bool IsSpineAnimCalled;

		public bool IswaterWowModeimageCompleted;

		public bool IsDoSaveChangesCalled;

		[SerializeField]
		private AudioClip Imagecomplete_waterwow;

		public int SelectedNumber;

		public SpriteRenderer Stickertemplate;

		private bool IsHelpPending;

		public bool IsHalfImageRevealed;

		public List<int> FillColorRatio;

		private Thread thread;

		private Thread thread1;

		private Texture2D tmpTexture2D;

		private Texture2D tex;

		private RenderTexture MydownscaledRT;

		public Texture2D MyTemp;

		private Color32 _color_1;

		private Color32 _color_2;

		private Color _color1;

		private int _regionMaxAlpha;

		public List<Sprite> MyTest;

		public List<int> DestoryNumberList;

		public List<Color32> ColorCollection;

		private bool IsremoveSkecthPen;

		private int RightMatchCount;

		public Vector2 RenderTextureSize { get; private set; }

		public Vector2 Size => default(Vector2);

		public Texture2D TmpTexture2D => null;

		private string SaveDirectory => null;

		public string SaveFilePath_1 => null;

		public string SaveFilePath => null;

		[IteratorStateMachine(typeof(_003CSetTexturedata_003Ed__58))]
		public IEnumerator SetTexturedata(string ModeType)
		{
			return null;
		}

		private void SpawnStylus()
		{
		}

		public static void SpawnNewColorsPopup()
		{
		}

		public Texture2D NewMethod_Updated(Material material, int antialiasing, FilterMode filterMode, int width, int height, SimplySVGImporter importer)
		{
			return null;
		}

		private void RenderMesh(int width, int height, Material material, Mesh mesh)
		{
		}

		private static void mythreadtest(object obj)
		{
		}

		private static void mythreadtest_1(object obj)
		{
		}

		[IteratorStateMachine(typeof(_003CRenderGLToTexture_1_003Ed__67))]
		private IEnumerator RenderGLToTexture_1(TextAsset svgText, Material material, int antialiasing, FilterMode filterMode, CanvasController MyCanvas)
		{
			return null;
		}

		private void ClearGC()
		{
		}

		[IteratorStateMachine(typeof(_003CSetPatternForWaterWow_003Ed__69))]
		private IEnumerator SetPatternForWaterWow()
		{
			return null;
		}

		public void StopStartLionAnimation()
		{
		}

		public void CancelLionAnimInvoking(bool IsDisbaledCanavs = false)
		{
		}

		private void ShowLionAnim()
		{
		}

		public void SetInputBounds(bool isForSticker = false)
		{
		}

		private void SetupTmpTextureSize()
		{
		}

		public Vector2 GetSize()
		{
			return default(Vector2);
		}

		public bool isCoordWithinRect(Vector3 position)
		{
			return false;
		}

		private Texture2D GetTextureFromPersistantPath()
		{
			return null;
		}

		private void test1()
		{
		}

		private static void Update1DimArrayFrom2Dim<T>(T[,] twoDimArray, T[] oneDimArray)
		{
		}

		public static T[,] GetColor2DimArray<T>(T[] oneDimArray, int width, int height)
		{
			return null;
		}

		public bool LoadFromDiskOrClear()
		{
			return false;
		}

		public void DoSaveChangesToDisk()
		{
		}

		public void ShowImageRevealedParticle()
		{
		}

		private void RevealedImage()
		{
		}

		public void DeleteImageFromPath()
		{
		}

		public void ClearCanvs()
		{
		}

		public void ReadjsonFile(string SelectedImageName)
		{
		}

		public void ActiveErasedNumber(int SequenceNumber, int DisplayNumber = -1, bool IsColorFilled = false)
		{
		}

		public void FadeInOfNumbers()
		{
		}

		public void SetStickerData(Vector2 pos, Sprite stickerimg, bool IsFromxml = false)
		{
		}

		public void AddNumberInXml()
		{
		}

		public void CallNumberAnimation(int number, bool IsRemove = false, bool IsRemoveAll = false, string DestroyNumber = "0")
		{
		}

		private void RemoveSketchPen()
		{
		}

		public void DestoryNumObjOnNextClick()
		{
		}

		[IteratorStateMachine(typeof(_003CCallLevelCompleteAnimation_003Ed__116))]
		public IEnumerator CallLevelCompleteAnimation()
		{
			return null;
		}

		public void MySaveChangesToDisk()
		{
		}

		[IteratorStateMachine(typeof(_003CTestDoSaveChangesToDisk_003Ed__118))]
		private IEnumerator TestDoSaveChangesToDisk()
		{
			return null;
		}

		private void OnDisable()
		{
		}
	}
}
