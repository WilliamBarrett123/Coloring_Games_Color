using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using PaintCraft.Controllers;
using PaintCraft.Tools;
using UnityEngine;
using UnityEngine.UI;

public class CommonMode : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass94_0
	{
		public float Y1Up;

		public float Delay;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass94_1
	{
		public RectTransform rectTransform;

		public _003C_003Ec__DisplayClass94_0 CS_0024_003C_003E8__locals1;

		internal void _003CMoveColorPanelAnimation_003Eb__0()
		{
		}

		internal void _003CMoveColorPanelAnimation_003Eb__1()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CDisableBrushSizeContent_003Ed__114 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CommonMode _003C_003E4__this;

		public bool IsStickerDisabled;

		public bool IsBrushDisabled;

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
		public _003CDisableBrushSizeContent_003Ed__114(int _003C_003E1__state)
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
	private sealed class _003CEnableBrushSizeContent_003Ed__115 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool IsFromButton;

		public string ModeName;

		public CommonMode _003C_003E4__this;

		public Transform PressdButton;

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
		public _003CEnableBrushSizeContent_003Ed__115(int _003C_003E1__state)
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
	private sealed class _003CEnablePaintCraft_003Ed__89 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float Delay;

		public CommonMode _003C_003E4__this;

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
		public _003CEnablePaintCraft_003Ed__89(int _003C_003E1__state)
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
	private sealed class _003CModePanelButtonAnimtion_003Ed__109 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CommonMode _003C_003E4__this;

		private float _003CPos_003E5__2;

		private IEnumerator _003C_003E7__wrap2;

		private Transform _003Cchild_003E5__4;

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
		public _003CModePanelButtonAnimtion_003Ed__109(int _003C_003E1__state)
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

		private void _003C_003Em__Finally2()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CMoveColorPanelAnimation_003Ed__94 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CommonMode _003C_003E4__this;

		public Transform PressButton;

		private _003C_003Ec__DisplayClass94_0 _003C_003E8__1;

		private _003C_003Ec__DisplayClass94_1 _003C_003E8__2;

		private float _003CY1Down_003E5__2;

		private float _003CXpos_003E5__3;

		private int _003Ci_003E5__4;

		private int _003CChildIndex_003E5__5;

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
		public _003CMoveColorPanelAnimation_003Ed__94(int _003C_003E1__state)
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
	private sealed class _003CReArrangeObj_003Ed__88 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CommonMode _003C_003E4__this;

		public Transform DestroyObjName;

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
		public _003CReArrangeObj_003Ed__88(int _003C_003E1__state)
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
	private sealed class _003CSetSketpenData_003Ed__86 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CommonMode _003C_003E4__this;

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
		public _003CSetSketpenData_003Ed__86(int _003C_003E1__state)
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
	private sealed class _003CShowModeHelp_003Ed__75 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CommonMode _003C_003E4__this;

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
		public _003CShowModeHelp_003Ed__75(int _003C_003E1__state)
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
	private sealed class _003CShowObjectSizeHelp_003Ed__72 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool IsTrue;

		public CommonMode _003C_003E4__this;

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
		public _003CShowObjectSizeHelp_003Ed__72(int _003C_003E1__state)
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
	private sealed class _003CShowStickerSizeHelp_003Ed__73 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool IsTrue;

		public CommonMode _003C_003E4__this;

		private ParticleSystem.MainModule _003Cmain1_003E5__2;

		private int _003Ci_003E5__3;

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
		public _003CShowStickerSizeHelp_003Ed__73(int _003C_003E1__state)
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
	private sealed class _003CStart_003Ed__80 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CommonMode _003C_003E4__this;

		private float _003CXpos_003E5__2;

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
		public _003CStart_003Ed__80(int _003C_003E1__state)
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

	public static CommonMode Instance;

	[Header("Brushes")]
	[SerializeField]
	private Brush brush;

	[SerializeField]
	private Brush EraserBrush;

	[SerializeField]
	private Brush BrushWithoutRegion;

	[SerializeField]
	private Brush StampBrush;

	[SerializeField]
	private Brush BucketBrush;

	[SerializeField]
	private Brush InkBrush;

	[Header("Transforms")]
	[SerializeField]
	private Transform Content;

	[SerializeField]
	private Transform ParticleModeSelect;

	[SerializeField]
	private Transform Stickerparticle;

	[SerializeField]
	private Transform GlowmodeParticle;

	[SerializeField]
	private Transform EraserParticle;

	[SerializeField]
	private Transform BrushSizeContent;

	[SerializeField]
	private Transform BrushSizePoint;

	[SerializeField]
	private Transform StickerSizeContent;

	[SerializeField]
	private Transform StickerSizePoint;

	[SerializeField]
	private Transform PreviousButton;

	[SerializeField]
	private Transform Top_ColorBox;

	[SerializeField]
	private Transform Arrow;

	[SerializeField]
	private Transform Selected_Bg;

	[Header("Animation")]
	[SerializeField]
	private RuntimeAnimatorController ColorByNumber;

	[Header("Materials")]
	[SerializeField]
	private Material Mat;

	[Header("Texture")]
	[SerializeField]
	private Texture2D Green;

	[Header("AudioClips")]
	[SerializeField]
	private AudioClip ButtonTapSound;

	[Header("===== Public Fields =====")]
	public CanvasController Canvas;

	public Transform CurrentSelectedMode;

	public Transform StickerModeObj;

	public Transform ColorBox_BtnCrayon;

	public Transform ColorBox_BtnGlitter;

	public Transform ColorBox_BtnWater;

	public Transform ColorBox_BtnSticker;

	public Transform ColorBox_BtnPattern;

	public bool IsEraserButtonActive;

	private List<Transform> MyObj;

	private Transform Sticker_Particle;

	private Transform ContentObj;

	private Transform PaintCraft;

	private Transform ModePreviousButton;

	private Transform PreviousMode;

	private Transform BrushObj;

	private ParticleSystem Help_ps;

	private Coroutine ShowStickerSizeHelp_1;

	private Coroutine ShowObjectSizeHelp_1;

	private GridLayoutGroup gridLayoutGroup;

	private AudioSource audioSource;

	private ChangeColorOnClick changeColorOnClick;

	private Animator anim;

	private WaitForSeconds _delay;

	private WaitForSeconds _Delay1;

	private WaitForSeconds _Delay2;

	private WaitForSeconds _delay3;

	private float defaultSize;

	private float defaultStickerSize;

	private float EraserSize;

	private int PressedIndex;

	private int PreIndex;

	private int LastIndex;

	private bool IsTapToFillMode;

	private bool IsGlowMode;

	private bool IsFillColorMode;

	private bool Is123Mode;

	private bool IsBlankSheetMode;

	private bool IshelpPendig;

	private bool IsDestroy;

	private bool IsAnyconditionCalled;

	private bool isallowclick;

	private bool IsModeHelpDone;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void SpwanGameplayShareContent()
	{
	}

	private void SpwanHelpContent()
	{
	}

	private void EnableModeContent()
	{
	}

	[IteratorStateMachine(typeof(_003CShowObjectSizeHelp_003Ed__72))]
	private IEnumerator ShowObjectSizeHelp(bool IsTrue = false)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CShowStickerSizeHelp_003Ed__73))]
	private IEnumerator ShowStickerSizeHelp(bool IsTrue = false)
	{
		return null;
	}

	private void SetScale(Transform BrushObj, int i)
	{
	}

	[IteratorStateMachine(typeof(_003CShowModeHelp_003Ed__75))]
	private IEnumerator ShowModeHelp()
	{
		return null;
	}

	private void SetDefaultColorForHelp(Transform PressedButton)
	{
	}

	private void LoadPatternFromResources(string PatternName)
	{
	}

	private void LoadPatternFromResources_WaterColorMode(Color _colorCode)
	{
	}

	private void SetAnimationTrigger(Animator anim)
	{
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__80))]
	private IEnumerator Start()
	{
		return null;
	}

	private void NewColrsAndPatternsPopUpForEvent()
	{
	}

	public void EnableHelpAfterNewPopup()
	{
	}

	private void SetPatternDefaultColor(int index = 17)
	{
	}

	private void SetDefaultStickerParticle()
	{
	}

	private void SetParticleColor(float ColorValue)
	{
	}

	[IteratorStateMachine(typeof(_003CSetSketpenData_003Ed__86))]
	private IEnumerator SetSketpenData()
	{
		return null;
	}

	public void RemovedSketchPen(int i)
	{
	}

	[IteratorStateMachine(typeof(_003CReArrangeObj_003Ed__88))]
	private IEnumerator ReArrangeObj(Transform DestroyObjName)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CEnablePaintCraft_003Ed__89))]
	private IEnumerator EnablePaintCraft(float Delay)
	{
		return null;
	}

	private void CheckForHelp(Transform PressedButton)
	{
	}

	public void OnButtonClicked(Transform PressedButton)
	{
	}

	private void ShowClickedNumnberAnimation()
	{
	}

	private void SetColorPanelForHelp()
	{
	}

	[IteratorStateMachine(typeof(_003CMoveColorPanelAnimation_003Ed__94))]
	private IEnumerator MoveColorPanelAnimation(Transform PressButton)
	{
		return null;
	}

	private float CheckColorValue1(string ColorName)
	{
		return 0f;
	}

	private Color CheckColorCode(string ColorName)
	{
		return default(Color);
	}

	public void DisplayNumberAnimation(int DisplayNumber)
	{
	}

	private Transform GetPressedObj(int i)
	{
		return null;
	}

	public void OnEraserButtonPressed(bool doChangeScale = false, float value = 55f)
	{
	}

	private void DisableSelectedColorPen()
	{
	}

	public void OnUndoButtonPressed()
	{
	}

	public void OnClearCanvasButtonPressed()
	{
	}

	private void OnNextButtonClicked()
	{
	}

	private void CallDistroyAnimation()
	{
	}

	public void OnModeButtonClicked(Transform PressedButton)
	{
	}

	private void SetDefaultAnimation()
	{
	}

	private void ActiveStickerMode()
	{
	}

	private void DisableEraserParticle()
	{
	}

	[IteratorStateMachine(typeof(_003CModePanelButtonAnimtion_003Ed__109))]
	public IEnumerator ModePanelButtonAnimtion()
	{
		return null;
	}

	public void SetParticleDefaultColor()
	{
	}

	private void PlaySound(AudioClip clip)
	{
	}

	public void OnBrushSizeButtonUpdateClicked(Transform PressedButton)
	{
	}

	public void OnStickerSizeButtonUpdateClicked(Transform PressedButton)
	{
	}

	[IteratorStateMachine(typeof(_003CDisableBrushSizeContent_003Ed__114))]
	public IEnumerator DisableBrushSizeContent(bool IsStickerDisabled = true, bool IsBrushDisabled = true)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CEnableBrushSizeContent_003Ed__115))]
	private IEnumerator EnableBrushSizeContent(Transform PressdButton = null, string ModeName = null, bool IsFromButton = false)
	{
		return null;
	}

	private void resetBrushSize()
	{
	}

	private void ChangeParticleSize(float defaultValue = 0.8f)
	{
	}

	private void OnDisable()
	{
	}
}
