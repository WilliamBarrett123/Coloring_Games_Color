using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class NewColorsPopup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public NewColorsPopup _003C_003E4__this;

		public Transform targetObj;

		public int i;

		public TweenCallback _003C_003E9__0;

		public TweenCallback _003C_003E9__2;

		public TweenCallback _003C_003E9__4;

		internal void _003CMoveColors_003Eb__0()
		{
		}

		internal void _003CMoveColors_003Eb__2()
		{
		}

		internal void _003CMoveColors_003Eb__4()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CMoveColors_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NewColorsPopup _003C_003E4__this;

		public Transform targetObj;

		public Transform _categoryParent;

		private _003C_003Ec__DisplayClass17_0 _003C_003E8__1;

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
		public _003CMoveColors_003Ed__17(int _003C_003E1__state)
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

		public NewColorsPopup _003C_003E4__this;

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

	[SerializeField]
	private Transform CrayonColorsRow;

	[SerializeField]
	private Transform GlitterColorsRow;

	[SerializeField]
	private Transform PaintingColorsRow;

	[SerializeField]
	private Transform patterncolorsRow;

	[SerializeField]
	private Transform StickersRow;

	[SerializeField]
	private Transform newTag;

	[SerializeField]
	private Transform Stickerparticle;

	private Transform Sticker_Particle;

	[SerializeField]
	private AudioClip ColorSound;

	[SerializeField]
	private AudioClip StickerSound;

	[SerializeField]
	private AudioSource audioSource;

	private Transform targetColorBoxParent;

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

	[IteratorStateMachine(typeof(_003CStart_003Ed__15))]
	private IEnumerator Start()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CMoveColors_003Ed__17))]
	private IEnumerator MoveColors(Transform _categoryParent, Transform targetObj)
	{
		return null;
	}

	private void OnDisable()
	{
	}

	private void UpdateCanvasSortingOrder(Transform _categoryParent, int sortingOrder, string sortingLayerName)
	{
	}

	private void SetStickerParticle(Transform _categoryParent)
	{
	}
}
