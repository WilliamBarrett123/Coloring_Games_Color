using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using PaintCraft.Controllers;
using UnityEngine;
using UnityEngine.UI;

public class LevelComplete : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public LevelComplete _003C_003E4__this;

		public Transform obj_PictureCompleted;

		public Canvas cnvs;

		public Slerp_PicturetoartGallery slerp_PicturetoartGallery;

		public Transform Alpha_Obj;

		public TweenCallback _003C_003E9__3;

		public TweenCallback _003C_003E9__2;

		public TweenCallback _003C_003E9__1;

		internal void _003CStart_003Eb__0()
		{
		}

		internal void _003CStart_003Eb__1()
		{
		}

		internal void _003CStart_003Eb__2()
		{
		}

		internal void _003CStart_003Eb__3()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CDisablelevelComplete_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CDisablelevelComplete_003Ed__21(int _003C_003E1__state)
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
	private sealed class _003CPlayClip_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LevelComplete _003C_003E4__this;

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
		public _003CPlayClip_003Ed__19(int _003C_003E1__state)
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
	private sealed class _003CStart_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LevelComplete _003C_003E4__this;

		private _003C_003Ec__DisplayClass22_0 _003C_003E8__1;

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
		public _003CStart_003Ed__22(int _003C_003E1__state)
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
	private RawImage RegionImg;

	private string DirName;

	private CanvasController MyCanvas;

	[SerializeField]
	private Transform MainBoard;

	[SerializeField]
	private Transform objPictureCompleted;

	[SerializeField]
	private Transform ArtGalleryButton;

	public Transform Flash;

	public Transform Black_Bg;

	[SerializeField]
	private AudioClip FlashClip;

	[SerializeField]
	private AudioClip afterFlash;

	[SerializeField]
	private AudioClip kidsCheerSound;

	[SerializeField]
	private AudioClip GlitterSound;

	private bool IsNextClicked;

	private ExplicitKeyboardNavigation objExplicitKeyboardNavigation;

	private ExplicitKeyboardNavigation.Explicit_Selectable objExplicit_Selectable;

	private void OnEnable()
	{
	}

	public bool OnBackButton()
	{
		return false;
	}

	private void EnableArtGalleryButton()
	{
	}

	private void SpwanHelpContent()
	{
	}

	[IteratorStateMachine(typeof(_003CPlayClip_003Ed__19))]
	private IEnumerator PlayClip()
	{
		return null;
	}

	private void OnNextButtonClicked()
	{
	}

	[IteratorStateMachine(typeof(_003CDisablelevelComplete_003Ed__21))]
	private IEnumerator DisablelevelComplete()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__22))]
	private IEnumerator Start()
	{
		return null;
	}

	public Texture2D GetSpriteFromPersistantPath(string imgName)
	{
		return null;
	}

	private void OnDisable()
	{
	}
}
