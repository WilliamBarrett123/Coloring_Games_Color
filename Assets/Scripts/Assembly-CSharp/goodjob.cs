using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Spine;
using Spine.Unity;
using UnityEngine;

public class goodjob : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CGoodJobDance_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public goodjob _003C_003E4__this;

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
		public _003CGoodJobDance_003Ed__20(int _003C_003E1__state)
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
	private sealed class _003CRabbitMoveAfterGoodJOb_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public goodjob _003C_003E4__this;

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
		public _003CRabbitMoveAfterGoodJOb_003Ed__21(int _003C_003E1__state)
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
	private sealed class _003CStartAnimation_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public goodjob _003C_003E4__this;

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
		public _003CStartAnimation_003Ed__18(int _003C_003E1__state)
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
	private SkeletonGraphic RabbitSpineSkeletonAnimation;

	[SerializeField]
	private AudioClip BeforeGoodJobSound;

	[SerializeField]
	private AudioClip FireWork;

	[SerializeField]
	private AudioClip ClothAppear;

	[SerializeField]
	private AudioClip balloonTap;

	private GameObject GoodJob;

	private Transform Confettii;

	private int rabbitdance;

	[SerializeField]
	private AudioSource audioSource;

	[SerializeField]
	private GameObject balloonParticles;

	[SerializeField]
	private GameObject handClickAnimation;

	private int helpShowCount;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	private void onMusicChangeEvent()
	{
	}

	private void OnGameStart()
	{
	}

	private void OnNextButtonClicked()
	{
	}

	[IteratorStateMachine(typeof(_003CStartAnimation_003Ed__18))]
	private IEnumerator StartAnimation()
	{
		return null;
	}

	private void startHandClickAnimation()
	{
	}

	[IteratorStateMachine(typeof(_003CGoodJobDance_003Ed__20))]
	private IEnumerator GoodJobDance()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CRabbitMoveAfterGoodJOb_003Ed__21))]
	private IEnumerator RabbitMoveAfterGoodJOb()
	{
		return null;
	}

	private void RabbitAnimationsCompleteCallbacks(TrackEntry entry)
	{
	}

	private void PlayClip1(AudioClip CurrentClip)
	{
	}

	public void onBallonClicked(GameObject thisGameObject)
	{
	}
}
