using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.UI;

public class WorksheetSVGImporter : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CSetSavedData_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WorksheetSVGImporter _003C_003E4__this;

		private List<ApplyOverlay>.Enumerator _003C_003E7__wrap1;

		private ApplyOverlay _003Citem_003E5__3;

		private PartsInfo _003CfoundPart_003E5__4;

		private Color _003CfilledColor_003E5__5;

		private Color _003CoriginalColor_003E5__6;

		private Texture2D _003CfilledTexture_003E5__7;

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
		public _003CSetSavedData_003Ed__33(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public static WorksheetSVGImporter Instance;

	[SerializeField]
	private Material vectorMaterial;

	[SerializeField]
	private TextAsset svgTextAsset;

	[SerializeField]
	private TextAsset svgOutlineTextAsset;

	[SerializeField]
	public SpriteRenderer mainImage;

	[SerializeField]
	public SpriteRenderer outlineImage;

	private Transform maskImage;

	public SVGParser.SceneInfo sceneInfo;

	[SerializeField]
	private GameObject Sprite_template;

	public SaveWorksheetInfo objSaveWorksheetInfo;

	private string currentImageXMLPath;

	private VectorUtils.TessellationOptions tessOptions;

	public Camera cam;

	private RawImage Image;

	private string svgExtension;

	private const float zValue = -100f;

	private Transform textureContainer;

	private Transform outlineContainer;

	private Texture2D tex;

	public static Vector2 _offset;

	private Vector2 svgPivot;

	public Texture2D mainSVGTexture;

	private int totalCount;

	private List<ApplyOverlay> overlayList;

	[SerializeField]
	private List<Texture2D> texture2DTest;

	private void Awake()
	{
	}

	public void ResetCam()
	{
	}

	public Texture2D captureFinalImage()
	{
		return null;
	}

	private void Start()
	{
	}

	private void OnDisable()
	{
	}

	private void LoadSVG(string nameOfSVG)
	{
	}

	private void OnSVGOutlineLoadComplete(AsyncOperation operation)
	{
	}

	private void AssignOutline()
	{
	}

	private void OnSVGLoadComplete(AsyncOperation operation)
	{
	}

	private void PopulateSprite()
	{
	}

	[IteratorStateMachine(typeof(_003CSetSavedData_003Ed__33))]
	private IEnumerator SetSavedData()
	{
		return null;
	}

	private void ReplicateHierarchy(Transform source, RectTransform uiParent, Color color)
	{
	}

	public bool IsLevelCompleted()
	{
		return false;
	}

	private void MatchTransform(Transform source, RectTransform target, SpriteRenderer spriteRenderer)
	{
	}

	private void ReadFilledDataFromXML()
	{
	}

	public PartsInfo GetPartInforByName(string partName)
	{
		return null;
	}

	public void SaveCurrentPartData(string partName, Color originalColor, FillType fillType, Color newColor, string patternName)
	{
	}

	public void WriteFilledDataToXML()
	{
	}

	private string ToHexRGB(Color color)
	{
		return null;
	}

	public Color FromHexaToColor(string colorCode)
	{
		return default(Color);
	}
}
