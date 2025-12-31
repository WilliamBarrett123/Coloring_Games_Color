using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class NewColorsAndStickerPopup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public NewColorsAndStickerPopup _003C_003E4__this;

		public Transform targetObj;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public NewColorsAndStickerPopup _003C_003E4__this;

		public Transform targetColorBoxParent;

		public TweenCallback _003C_003E9__1;

		internal void _003CStart_003Eb__0()
		{
		}

		internal void _003CStart_003Eb__1()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CMoveColors_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NewColorsAndStickerPopup _003C_003E4__this;

		public Transform targetObj;

		public Transform _categoryParent;

		private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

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
		public _003CMoveColors_003Ed__10(int _003C_003E1__state)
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
	private sealed class _003CStart_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NewColorsAndStickerPopup _003C_003E4__this;

		private _003C_003Ec__DisplayClass8_0 _003C_003E8__1;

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
		public _003CStart_003Ed__8(int _003C_003E1__state)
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

	[SerializeField]
	private Transform CrayonColorsRow;

	[SerializeField]
	private Transform GlitterColorsRow;

	[SerializeField]
	private Transform PaintColorsRow;

	[SerializeField]
	private Transform StickersRow;

	[SerializeField]
	private Transform newTag;

	[SerializeField]
	private Transform ParticleModeSelect;

	private void OnEnable()
	{
	}

	public void ApplyCanvas(Transform item, int sortingOrder)
	{
	}

	public void RemoveCanvas(Transform item)
	{
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__8))]
	private IEnumerator Start()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CMoveColors_003Ed__10))]
	private IEnumerator MoveColors(Transform _categoryParent, Transform targetObj)
	{
		return null;
	}

	private void OnDisable()
	{
	}
}
