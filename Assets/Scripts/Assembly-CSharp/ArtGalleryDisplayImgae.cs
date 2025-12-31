using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ArtGalleryDisplayImgae : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003COnPrintButton_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ArtGalleryDisplayImgae _003C_003E4__this;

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
		public _003COnPrintButton_003Ed__19(int _003C_003E1__state)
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
	private sealed class _003COnShareButton_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ArtGalleryDisplayImgae _003C_003E4__this;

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
		public _003COnShareButton_003Ed__16(int _003C_003E1__state)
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

	public RawImage image;

	public string DirName;

	private string FilePath;

	[SerializeField]
	private Transform HoldContent;

	[SerializeField]
	private Transform btn_print;

	[SerializeField]
	private Transform btn_share;

	[SerializeField]
	private Sprite ShareIcon_iOS;

	[SerializeField]
	private Sprite ShareIcon_Windows;

	[SerializeField]
	private Image img_share;

	public static ArtGalleryDisplayImgae Instance;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	public void OnCloseButtonPressed(Transform thisGameObject)
	{
	}

	public void OnShareButtonPressed(Transform thisGameObject)
	{
	}

	public void OnPrintButtonPressed(Transform thisGameObject)
	{
	}

	private void ClosePopup()
	{
	}

	[IteratorStateMachine(typeof(_003COnShareButton_003Ed__16))]
	private IEnumerator OnShareButton()
	{
		return null;
	}

	public void OnShareButtonAfterPassword()
	{
	}

	public void OnPrintButtonAfterPassword()
	{
	}

	[IteratorStateMachine(typeof(_003COnPrintButton_003Ed__19))]
	private IEnumerator OnPrintButton()
	{
		return null;
	}

	private void OnDisable()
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

	private void OnApplicationFocus(bool focusStatus)
	{
	}

	public void SetSelectableObjectWithDelay()
	{
	}
}
