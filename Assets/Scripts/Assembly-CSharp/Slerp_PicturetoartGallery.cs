using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Slerp_PicturetoartGallery : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CMoveToPosition_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Slerp_PicturetoartGallery _003C_003E4__this;

		private float _003CtimeStamp_003E5__2;

		private Vector3 _003CcurrentPos_003E5__3;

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
		public _003CMoveToPosition_003Ed__11(int _003C_003E1__state)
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
	private sealed class _003COnCompleteAnim_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Slerp_PicturetoartGallery _003C_003E4__this;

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
		public _003COnCompleteAnim_003Ed__12(int _003C_003E1__state)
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
	private sealed class _003COnStartAnim_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Slerp_PicturetoartGallery _003C_003E4__this;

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
		public _003COnStartAnim_003Ed__13(int _003C_003E1__state)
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

	private Vector3 startPos;

	private Vector3 endPos;

	private float timeToTravel;

	private Transform Alpha_Obj;

	private Transform ArtGalleryButton;

	private Transform obj_PictureCompleted;

	private AudioClip GlitterSound;

	private Vector3 startPosition;

	private Vector3 endPosition;

	private Vector3 bending;

	public void startAnimation(Vector3 sPos, Vector3 ePos, Transform _obj_PictureCompleted, Transform _Alpha_Obj, Transform _ArtGalleryButton, AudioClip _GlitterSound, float _time = 0.7f)
	{
	}

	[IteratorStateMachine(typeof(_003CMoveToPosition_003Ed__11))]
	private IEnumerator MoveToPosition()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003COnCompleteAnim_003Ed__12))]
	private IEnumerator OnCompleteAnim()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003COnStartAnim_003Ed__13))]
	private IEnumerator OnStartAnim()
	{
		return null;
	}
}
