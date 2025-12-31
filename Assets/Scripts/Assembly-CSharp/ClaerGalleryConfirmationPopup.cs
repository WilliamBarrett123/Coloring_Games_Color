using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using PaintCraft.Controllers;
using UnityEngine;
using UnityEngine.UI;

public class ClaerGalleryConfirmationPopup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CStart_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ClaerGalleryConfirmationPopup _003C_003E4__this;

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
		public _003CStart_003Ed__6(int _003C_003E1__state)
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

	public Transform Obj;

	public Text txt_header;

	public Text txt_desc;

	private string DirName;

	[SerializeField]
	private Image backBg;

	private CanvasController canvas;

	private bool IsYesButtonCliked;

	[IteratorStateMachine(typeof(_003CStart_003Ed__6))]
	private IEnumerator Start()
	{
		return null;
	}

	public void onYesButtonClicked(GameObject thisGameObject)
	{
	}

	private void onYesButton()
	{
	}

	public bool OnBackButton()
	{
		return false;
	}

	private void RemoveImageFromList(List<ImageData> Datalist, string ImageName)
	{
	}

	public void onNoButtonClicked(GameObject thisGameObject)
	{
	}

	private void onNoButton()
	{
	}

	private void OnDisable()
	{
	}

	private void OnEnable()
	{
	}

	private void OnApplicationFocus(bool focusStatus)
	{
	}
}
