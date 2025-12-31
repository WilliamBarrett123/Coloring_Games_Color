using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using PaintCraft.Controllers;
using UnityEngine;

public class GamePlayUI : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCloseCamera_003Ed__65 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GamePlayUI _003C_003E4__this;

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
		public _003CCloseCamera_003Ed__65(int _003C_003E1__state)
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
	private sealed class _003COnChangeAndMoveBackground_003Ed__66 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GamePlayUI _003C_003E4__this;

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
		public _003COnChangeAndMoveBackground_003Ed__66(int _003C_003E1__state)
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
	private sealed class _003CSpawnSelectPictureScreen_003Ed__45 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GamePlayUI _003C_003E4__this;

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
		public _003CSpawnSelectPictureScreen_003Ed__45(int _003C_003E1__state)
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
	private sealed class _003CStartGameMode_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GamePlayUI _003C_003E4__this;

		private GameObject _003C_switch_CurrentGameMode_003E5__2;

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
		public _003CStartGameMode_003Ed__44(int _003C_003E1__state)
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
	private sealed class _003CsetPaintcraft_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GamePlayUI _003C_003E4__this;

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
		public _003CsetPaintcraft_003Ed__35(int _003C_003E1__state)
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

	public static GamePlayUI Instance;

	[HideInInspector]
	public bool isHelpLevel;

	public Canvas LionCanvas;

	public Canvas ExitToast;

	public Canvas RubbyCanvas;

	public Canvas Board_rubbycanvas;

	public Transform gameplayCloseTransform;

	public Transform nextButtonTransform;

	public Transform Eraserbutton;

	public Transform Undobutton;

	[HideInInspector]
	public float XpositionMove;

	[HideInInspector]
	public bool isReportGenerate;

	[HideInInspector]
	public int GameModeScreenCount;

	public GameObject currentGameMode;

	public bool IsSelectPictureCalled;

	public bool IslevelCompletedCalled;

	public bool IsMoveCurrentBgCalled;

	public Transform ArtGalleryButton;

	public bool IsNextClicked;

	public bool IsClearImage;

	private Transform PaintCraft;

	private CanvasController Canvas;

	private float LucasMovePos;

	private Transform DuplicatePaintCraft;

	private bool IsSelectPictureScreenSpawn;

	private WaitForSeconds _delay1;

	public static event Action OnNextClickedEvent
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

	public static event Action onMusicChangeEvent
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

	public static event Action OnGameStartEvent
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

	private void ResolutionEvent(Vector2 size)
	{
	}

	[IteratorStateMachine(typeof(_003CsetPaintcraft_003Ed__35))]
	private IEnumerator setPaintcraft()
	{
		return null;
	}

	private void ResetAllData()
	{
	}

	private void OnDisable()
	{
	}

	public bool OnBackButton()
	{
		return false;
	}

	private void ShowExitToast()
	{
	}

	public void SetParentOfPaintCraft()
	{
	}

	private void HideExitToast()
	{
	}

	[IteratorStateMachine(typeof(_003CStartGameMode_003Ed__44))]
	public IEnumerator StartGameMode()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CSpawnSelectPictureScreen_003Ed__45))]
	private IEnumerator SpawnSelectPictureScreen()
	{
		return null;
	}

	public void MoveCurrentMode(string NextScreen)
	{
	}

	public void StartGamePlay()
	{
	}

	public void EnableRubbyCanvas(bool IsBordRubby = false)
	{
	}

	public void DisableRubbyCanvas(bool IsBordRubby = false, bool IsFalseBoth = false)
	{
	}

	public void DisableLionCanvas(bool IsFromLevelComplete = false, bool IsDisabled = false, bool IsLionNo = false)
	{
	}

	public void DisableLionCanvasOnly()
	{
	}

	public void EnableLionCanvas(bool directEnabled = false, bool IsEnabled = false, bool IsNoAnim = false)
	{
	}

	private void DisableCloseButton()
	{
	}

	private void DisableCloseSlider()
	{
	}

	public void EnableCloseButton()
	{
	}

	private void DisableGameplayButtons()
	{
	}

	public void EnableGameplayButtons(bool doShowEraserButton = false)
	{
	}

	public void AnimateGameplayNext()
	{
	}

	public void OnNextButtonEnable()
	{
	}

	public void onMusicChangeCalled()
	{
	}

	public void UpdateSpecialScreenCount(bool IsTrue = false)
	{
	}

	public void OnNextButtonPressed(GameObject thisGameObject)
	{
	}

	private void OnNextButton()
	{
	}

	[IteratorStateMachine(typeof(_003CCloseCamera_003Ed__65))]
	public IEnumerator CloseCamera()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003COnChangeAndMoveBackground_003Ed__66))]
	private IEnumerator OnChangeAndMoveBackground()
	{
		return null;
	}

	public void SetLionCanvasPos()
	{
	}

	public void MoveColorPagesMode(string NextScreen)
	{
	}
}
