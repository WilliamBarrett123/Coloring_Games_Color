using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Google.Play.Common;
using Google.Play.Review;
using UnityEngine;

public class NativeReview_Manager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CLaunchFlowCoroutine_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NativeReview_Manager _003C_003E4__this;

		private PlayAsyncOperation<VoidResult, ReviewErrorCode> _003ClaunchFlowOperation_003E5__2;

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
		public _003CLaunchFlowCoroutine_003Ed__17(int _003C_003E1__state)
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
	private sealed class _003CRequestFlowCoroutine_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NativeReview_Manager _003C_003E4__this;

		private PlayAsyncOperation<PlayReviewInfo, ReviewErrorCode> _003CrequestFlowOperation_003E5__2;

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
		public _003CRequestFlowCoroutine_003Ed__16(int _003C_003E1__state)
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
	private sealed class _003CShowNativeReview_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public NativeReview_Manager _003C_003E4__this;

		public bool isFromButtonClick;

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
		public _003CShowNativeReview_003Ed__13(int _003C_003E1__state)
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

	public static NativeReview_Manager Instance;

	private static PlayReviewInfo _playReviewInfo;

	private ReviewManager _reviewManager;

	public bool isRequestSuccess;

	[HideInInspector]
	public int AutoLaunchStarRatingLaunchCount_NewUser;

	public static bool IsReviewFlowCompleted => false;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void requestreview()
	{
	}

	public void InitializeReviewDemo()
	{
	}

	public bool DisplayReviewConditions(float delay = 0f, bool isFromButtonClick = false)
	{
		return false;
	}

	private void SpawnRateForGame()
	{
	}

	[IteratorStateMachine(typeof(_003CShowNativeReview_003Ed__13))]
	private IEnumerator ShowNativeReview(float delay = 0f, bool isFromButtonClick = false)
	{
		return null;
	}

	public void RequestReviewFlow()
	{
	}

	public void LaunchReviewFlow()
	{
	}

	[IteratorStateMachine(typeof(_003CRequestFlowCoroutine_003Ed__16))]
	private IEnumerator RequestFlowCoroutine(bool isStepRequest)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CLaunchFlowCoroutine_003Ed__17))]
	private IEnumerator LaunchFlowCoroutine()
	{
		return null;
	}

	public bool IsSupportNativeReview()
	{
		return false;
	}
}
