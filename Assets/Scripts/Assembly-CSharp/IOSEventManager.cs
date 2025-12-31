using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class IOSEventManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CIOSEventAction_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float _delay;

		public IOSEventManager _003C_003E4__this;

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
		public _003CIOSEventAction_003Ed__5(int _003C_003E1__state)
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

	public static IOSEventManager Instance;

	public string myEventName;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void onDeepLinkActivated(string url)
	{
	}

	[IteratorStateMachine(typeof(_003CIOSEventAction_003Ed__5))]
	public IEnumerator IOSEventAction(float _delay = 1f)
	{
		return null;
	}
}
