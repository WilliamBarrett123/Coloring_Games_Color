using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ParticleDespawner : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDespawnObject_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ParticleDespawner _003C_003E4__this;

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
		public _003CDespawnObject_003Ed__7(int _003C_003E1__state)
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
	private float Delay;

	[SerializeField]
	private bool isAutomaticDespawner;

	[SerializeField]
	private bool DespwnParticle;

	private bool isTransformDespawn;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void onParticleDespawner()
	{
	}

	[IteratorStateMachine(typeof(_003CDespawnObject_003Ed__7))]
	private IEnumerator DespawnObject()
	{
		return null;
	}
}
