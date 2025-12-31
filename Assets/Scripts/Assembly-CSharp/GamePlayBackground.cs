using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using PaintCraft.Controllers;
using UnityEngine;

public class GamePlayBackground : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CMoveGamePlayBackground_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GamePlayBackground _003C_003E4__this;

		private bool _003CisStartGamePlay_003E5__2;

		private GameObject _003CNewGamePlayBG_003E5__3;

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
		public _003CMoveGamePlayBackground_003Ed__15(int _003C_003E1__state)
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
	private sealed class _003CMoveGamePlayBackgroundColorPages_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GamePlayBackground _003C_003E4__this;

		private bool _003CisStartGamePlay_003E5__2;

		private GameObject _003CNewGamePlayBG_003E5__3;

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
		public _003CMoveGamePlayBackgroundColorPages_003Ed__17(int _003C_003E1__state)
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

	private GameObject Main_GamePlay_Background;

	private int GamePlayBG;

	private int GameplayCount;

	private string NextScreenName;

	private Vector3 Vector3One;

	private Vector3 Vector3Zero;

	private CanvasController MyCanvas;

	private bool IsSelectPictureCalled;

	private bool IsGoodJobBg;

	private void OnEnable()
	{
	}

	private void ArtGalleryButton()
	{
	}

	private void OnDisable()
	{
	}

	private void ResetRectTransform(GameObject thisObject)
	{
	}

	private bool isNextStartGamePlay()
	{
		return false;
	}

	private string CheckforGoodJob()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CMoveGamePlayBackground_003Ed__15))]
	public IEnumerator MoveGamePlayBackground()
	{
		return null;
	}

	private void SoundChangeEventFire()
	{
	}

	[IteratorStateMachine(typeof(_003CMoveGamePlayBackgroundColorPages_003Ed__17))]
	public IEnumerator MoveGamePlayBackgroundColorPages()
	{
		return null;
	}
}
