using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class HoldLoading : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public Transform displayTextTransform;

		public TweenCallback _003C_003E9__0;

		internal void _003CDisplayAnimationCount_003Eb__0()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CDisplayAnimationCount_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HoldLoading _003C_003E4__this;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

		private Text _003CdisplayNumber_003E5__2;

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
		public _003CDisplayAnimationCount_003Ed__14(int _003C_003E1__state)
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

	public static HoldLoading Instance;

	[SerializeField]
	private GameObject Loading2;

	[SerializeField]
	private GameObject Loading1;

	public float Delay;

	public bool IsHoldDone;

	[SerializeField]
	private CanvasGroup canvasgroup;

	private bool IsdoNeedToDestroy;

	private WaitForSeconds _delay1;

	private void OnEnable()
	{
	}

	private void Awake()
	{
	}

	public void OnDownEvent(bool NeedToDestroy = false)
	{
	}

	private void DeactiveGameObject()
	{
	}

	public void OnUpEvent(bool NeedToDestroy = false)
	{
	}

	public void InvokeLoadingCancel()
	{
	}

	[IteratorStateMachine(typeof(_003CDisplayAnimationCount_003Ed__14))]
	private IEnumerator DisplayAnimationCount()
	{
		return null;
	}

	private void OnDisable()
	{
	}
}
