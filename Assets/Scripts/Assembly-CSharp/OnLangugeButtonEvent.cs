using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class OnLangugeButtonEvent : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003COnLangaugeButton_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public OnLangugeButtonEvent _003C_003E4__this;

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
		public _003COnLangaugeButton_003Ed__8(int _003C_003E1__state)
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
	private Transform HoldContent_Template;

	[SerializeField]
	private bool IsFromMainScreen;

	private Transform HoldContent;

	private CanvasGroup holdcanvasgroup;

	private void LoadHoldContent()
	{
	}

	public void OnLanguageButtonUpEvent()
	{
	}

	private void SetLayer()
	{
	}

	public void OnLanguageButtoneDownEvent()
	{
	}

	[IteratorStateMachine(typeof(_003COnLangaugeButton_003Ed__8))]
	private IEnumerator OnLangaugeButton()
	{
		return null;
	}
}
