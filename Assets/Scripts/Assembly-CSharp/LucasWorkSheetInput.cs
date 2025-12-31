using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class LucasWorkSheetInput : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CSetArray_003Ed__38 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LucasWorkSheetInput _003C_003E4__this;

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
		public _003CSetArray_003Ed__38(int _003C_003E1__state)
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
	private sealed class _003CSpawnColorPopUp_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CSpawnColorPopUp_003Ed__16(int _003C_003E1__state)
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
	private sealed class _003CStart_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LucasWorkSheetInput _003C_003E4__this;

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
		public _003CStart_003Ed__15(int _003C_003E1__state)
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
	private sealed class _003CStartPinchHelp_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LucasWorkSheetInput _003C_003E4__this;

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
		public _003CStartPinchHelp_003Ed__17(int _003C_003E1__state)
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

	private bool isZoomed;

	private RawImage rg;

	private InputAction tapAction;

	private InputAction moveAction;

	private InputAction scrollZoom;

	private InputAction pinchZoom;

	private bool AllowTap;

	private bool isPinchHelpAvaialble;

	[SerializeField]
	private GameObject PinchHelp;

	private float speedOfMove;

	private bool isMousePressed;

	private bool isPinching;

	private Transform TouchParticle;

	private Transform cameraRef;

	public RenderTexture renderTexture;

	[SerializeField]
	private FillType currentFillType;

	[SerializeField]
	private Texture2D currentTexture;

	[SerializeField]
	private Color screenReadColor;

	[SerializeField]
	private Color screenWriteColor;

	private Color[] colorArray;

	private Color[,] colorArray2D;

	[SerializeField]
	private AudioClip ColorFill;

	public static event Action<Color, FillType, Color[,], Color, string> FillColorEvent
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

	private void SetupTapAction()
	{
	}

	private void OnTap(InputAction.CallbackContext obj)
	{
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__15))]
	private IEnumerator Start()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CSpawnColorPopUp_003Ed__16))]
	private IEnumerator SpawnColorPopUp()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CStartPinchHelp_003Ed__17))]
	private IEnumerator StartPinchHelp()
	{
		return null;
	}

	private void OnEnable()
	{
	}

	private void scrollZoom_performed(InputAction.CallbackContext context)
	{
	}

	private void OnDisable()
	{
	}

	private void MoveAction_performed(InputAction.CallbackContext context)
	{
	}

	private void ShowTapParticle(Vector2 position)
	{
	}

	private void HandleBeforeInputUpdate()
	{
	}

	private void PerformZoom()
	{
	}

	public void UpdateTextureData(FillType fillType, Texture2D texture2D, Color color)
	{
	}

	[IteratorStateMachine(typeof(_003CSetArray_003Ed__38))]
	private IEnumerator SetArray()
	{
		return null;
	}

	private void DoStuffOnSucccesTap(Vector2 mousePos)
	{
	}

	public static T[,] GetColor2DimArray<T>(T[] oneDimArray, int width, int height)
	{
		return null;
	}
}
