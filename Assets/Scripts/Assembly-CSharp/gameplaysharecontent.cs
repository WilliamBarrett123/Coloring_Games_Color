using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using PaintCraft.Controllers;
using UnityEngine;

public class gameplaysharecontent : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003COnDeleteButton_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public gameplaysharecontent _003C_003E4__this;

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
		public _003COnDeleteButton_003Ed__36(int _003C_003E1__state)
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
	private sealed class _003COnPrintButton_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public gameplaysharecontent _003C_003E4__this;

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
		public _003COnPrintButton_003Ed__24(int _003C_003E1__state)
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
	private sealed class _003COnShareButton_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public gameplaysharecontent _003C_003E4__this;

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
		public _003COnShareButton_003Ed__22(int _003C_003E1__state)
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

	public static gameplaysharecontent Instance;

	private CanvasController Canvas;

	private string DirName;

	private string FilePath;

	[SerializeField]
	private Transform HoldContent;

	[SerializeField]
	private Transform Content;

	[SerializeField]
	private Transform Obj_Bg;

	[SerializeField]
	private Transform Btn_Print;

	[SerializeField]
	private Transform Btn_Share;

	[SerializeField]
	private Transform Btn_Delete;

	[SerializeField]
	private Transform Btn_Edit;

	[SerializeField]
	private Transform black_bg;

	[SerializeField]
	private Sprite Glowmode;

	[SerializeField]
	private Sprite Blanksheet;

	[SerializeField]
	private Sprite Ios;

	[SerializeField]
	private Sprite windows;

	private ExplicitKeyboardNavigation objExplicitKeyboardNavigation;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	public void NewDisableContent()
	{
	}

	public void OnDeleteButtonPressed(Transform thisGameObject)
	{
	}

	public void OnShareButtonPressed(Transform thisGameObject)
	{
	}

	[IteratorStateMachine(typeof(_003COnShareButton_003Ed__22))]
	private IEnumerator OnShareButton()
	{
		return null;
	}

	public void OnShareButtonAfterPassword()
	{
	}

	[IteratorStateMachine(typeof(_003COnPrintButton_003Ed__24))]
	private IEnumerator OnPrintButton()
	{
		return null;
	}

	public void OnPrintButtonAfterPassword()
	{
	}

	public void OnEditButtonPressed(Transform thisGameObject)
	{
	}

	private void OneditClick()
	{
	}

	public void DisableContent(float Delay = 0.2f)
	{
	}

	public void OnPrintShareUpEvent()
	{
	}

	public void OnPrintShareDownEvent()
	{
	}

	public void OnPrintUpEvent()
	{
	}

	public void OnPrintDownEvent()
	{
	}

	public void OnPrintButtonPressed(Transform thisGameObject)
	{
	}

	public void OnDeleteUpEvent()
	{
	}

	public void OnDeleteDownEvent()
	{
	}

	[IteratorStateMachine(typeof(_003COnDeleteButton_003Ed__36))]
	private IEnumerator OnDeleteButton()
	{
		return null;
	}

	public void OnDeleteButtonAfterPassword()
	{
	}

	private void OnDisable()
	{
	}
}
