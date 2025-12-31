using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class PixelManager : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler
{
	[CompilerGenerated]
	private sealed class _003CAnimateCompletePixelBoard_003Ed__56 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<Color32> pixelSequenceColor;

		public PixelManager _003C_003E4__this;

		private int _003Ci_003E5__2;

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
		public _003CAnimateCompletePixelBoard_003Ed__56(int _003C_003E1__state)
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
	private sealed class _003CStartGame_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PixelManager _003C_003E4__this;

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
		public _003CStartGame_003Ed__29(int _003C_003E1__state)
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

	public static PixelManager instance;

	[SerializeField]
	private RectTransform _pixelQuestionBoard;

	[SerializeField]
	private RectTransform _pixelAnswerBoard;

	[SerializeField]
	private RectTransform _colorSwatchContainer;

	[SerializeField]
	private RectTransform _safeArea;

	[SerializeField]
	private RectTransform _completeConfetti;

	private string _preferredImages;

	[SerializeField]
	private GameObject _handHelp;

	[SerializeField]
	private GameObject _numberButton;

	private GameObject _pixelCell;

	private GameObject _colorSwatch;

	public Texture2D QuestionTexture;

	public List<Texture2D> _lstQuestionsTextures;

	public List<cellInfo> _cellInformation;

	public List<Color32> _cellColorsForQuestion;

	public List<Color32> _cellColors;

	[SerializeField]
	private AudioSource _audioSource;

	[SerializeField]
	private AudioClip _tapSound;

	[SerializeField]
	private AudioClip _completeSound;

	[SerializeField]
	private List<AudioClip> _motivationSounds;

	private int _animationObjectIndex;

	private Dictionary<int, List<Pixel>> PixelGroups;

	private Dictionary<Color, int> Colors;

	private Dictionary<int, int> FilledColorsCount;

	private List<GameObject> _fillSequencePixels;

	private int ID;

	private Pixel[,] Pixels;

	private List<ColorSwatch> _colorSwatches;

	private bool isSwatchUpdates;

	private bool isCalledFromResolution;

	private Vector3 positionOfFirstObject;

	private List<Transform> _objectsForHint;

	private bool isGameCompleted;

	[SerializeField]
	private GameObject nextButtonTransform;

	public Color selectedColor;

	private bool isNumberActive;

	private bool IsCloseCalled;

	public List<Color32> _darkColors;

	private string _lastDragged;

	public static event Action<Color> OnColorSelection
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action OnNumberPressedEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action OnOutlineHideEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action OnHintEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void CheckForHandHelp()
	{
	}

	private void MakeHintIdleAndPlayMoveAnimation()
	{
	}

	private void ResetHintObjects()
	{
	}

	[IteratorStateMachine(typeof(_003CStartGame_003Ed__29))]
	private IEnumerator StartGame()
	{
		return null;
	}

	private void OnDisable()
	{
	}

	private void OnRectTransformDimensionsChange()
	{
	}

	private void ResolutioNChange(Vector2 temp)
	{
	}

	private void SetUI()
	{
	}

	public void EnableCloseButton()
	{
	}

	private void calculateSpaceAvailable()
	{
	}

	private void CalculateSpaceAvailableForQuestion()
	{
	}

	private void FillSelectionPanel()
	{
	}

	private void SetLightColorToText(Color color, GameObject go)
	{
	}

	private void SetHelpPosition()
	{
	}

	private void TakePixelsForHintAnimation(Color selectedColor)
	{
	}

	public void RemoveColorSwatch(Color color, GameObject pixel)
	{
	}

	private void ResetColors()
	{
	}

	private void OnComplete()
	{
	}

	[IteratorStateMachine(typeof(_003CAnimateCompletePixelBoard_003Ed__56))]
	private IEnumerator AnimateCompletePixelBoard(List<Color32> pixelSequenceColor)
	{
		return null;
	}

	public void OnNextButtonEnable()
	{
	}

	public void OnNextButtonClick(GameObject nextButton)
	{
	}

	private void ResetGameData()
	{
	}

	public void OnColorClick(GameObject btn, Color c, string g_name)
	{
	}

	public void OnNumberButtonPressed(GameObject btn)
	{
	}

	public void OnHintButtonPressed(GameObject btn)
	{
	}

	public bool OnBackButton()
	{
		return false;
	}

	public void OnDrag(PointerEventData eventData)
	{
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
	}

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	private void PlaySound(AudioClip clip)
	{
	}

	private void AdjustHorizontalSpacing(int childCount)
	{
	}
}
