using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ColorPagesPopUp : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass36_0
	{
		public float Y1Up;

		public float Delay;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass36_1
	{
		public RectTransform rectTransform;

		public _003C_003Ec__DisplayClass36_0 CS_0024_003C_003E8__locals1;

		internal void _003CMoveColorPanelAnimation_003Eb__0()
		{
		}

		internal void _003CMoveColorPanelAnimation_003Eb__1()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CModePanelButtonAnimtion_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ColorPagesPopUp _003C_003E4__this;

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
		public _003CModePanelButtonAnimtion_003Ed__37(int _003C_003E1__state)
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
	private sealed class _003CMoveColorPanelAnimation_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ColorPagesPopUp _003C_003E4__this;

		public Transform PressButton;

		private _003C_003Ec__DisplayClass36_0 _003C_003E8__1;

		private _003C_003Ec__DisplayClass36_1 _003C_003E8__2;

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
		public _003CMoveColorPanelAnimation_003Ed__36(int _003C_003E1__state)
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

	public static ColorPagesPopUp Instance;

	private LucasWorkSheetInput lucasWorkSheetInput;

	private Transform TopColorBox;

	private Transform CrayonColorMode;

	private Transform WaterColorMode;

	private Transform GlitterColorMode;

	private Transform PatternColorMode;

	private Transform LastSelectedTopBox;

	[SerializeField]
	private Transform CurrentSelectedMode;

	[SerializeField]
	private Transform LastSelectedMode;

	private Transform mainContent;

	private Transform mask;

	public Transform selectedObj;

	public Transform selectedParticle;

	public Transform Btn_CrayonColorMode;

	public Transform Btn_WaterColorMode;

	public Transform Btn_GlitterColorMode;

	public Transform Btn_PatternColorMode;

	public Transform Btn_AutomatiColorMode;

	[SerializeField]
	private AudioClip colorChange;

	[SerializeField]
	private AudioClip SwapSound;

	private Transform Arrow;

	[SerializeField]
	private ColorPagesClose colorPagesClose;

	public FillType currentFillType;

	[SerializeField]
	private Texture2D currentTexture;

	[SerializeField]
	private Color32 screenWriteColor;

	private string subModeName;

	private bool _AllowInput;

	private int LastIndex;

	private int PressedIndex;

	private int PreIndex;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnModeClick(Transform transform)
	{
	}

	private void OnColorPencilClick(Transform transform)
	{
	}

	public void UpdateTextureData()
	{
	}

	[IteratorStateMachine(typeof(_003CMoveColorPanelAnimation_003Ed__36))]
	private IEnumerator MoveColorPanelAnimation(Transform PressButton)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CModePanelButtonAnimtion_003Ed__37))]
	public IEnumerator ModePanelButtonAnimtion()
	{
		return null;
	}
}
