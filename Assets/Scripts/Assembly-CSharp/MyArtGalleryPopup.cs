using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MyArtGalleryPopup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003COnPhotoButton_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Transform Pressedbutton;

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
		public _003COnPhotoButton_003Ed__13(int _003C_003E1__state)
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
	private sealed class _003CStart_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MyArtGalleryPopup _003C_003E4__this;

		private WaitForSeconds _003C_delay_003E5__2;

		private int _003Ccount_003E5__3;

		private int _003CcolorPagesCount_003E5__4;

		private List<ImageData> _003CcolorData_003E5__5;

		private int _003Ci_003E5__6;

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
		public _003CStart_003Ed__8(int _003C_003E1__state)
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
	private Transform Template;

	[SerializeField]
	private Transform ParentObj;

	[SerializeField]
	private Transform Template_other;

	private string DirName;

	private string ImageName;

	private AudioClip LastClip;

	private static int LastLength;

	private List<ExplicitKeyboardNavigation.Explicit_Selectable> temp_ExplicitKeyboardNavigation;

	[SerializeField]
	private GameObject btnClose;

	private void OnEnable()
	{
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__8))]
	private IEnumerator Start()
	{
		return null;
	}

	private Sprite IsImgExistInPersistantPath(string imgName)
	{
		return null;
	}

	public void OnCloseButtonPressed(Transform thisGameObject)
	{
	}

	private void ClosePopup()
	{
	}

	public void OnPhotoButtonPressed(Transform thisGameObject)
	{
	}

	[IteratorStateMachine(typeof(_003COnPhotoButton_003Ed__13))]
	private IEnumerator OnPhotoButton(Transform Pressedbutton)
	{
		return null;
	}

	private void OnDisable()
	{
	}

	private void EnabledMeshObj()
	{
	}

	public void RemoveFromSelectableList()
	{
	}

	private void AddSelectableInListForNavigation()
	{
	}

	public void OnScrollValueChange()
	{
	}

	private void ClearSelectableList()
	{
	}

	private void AddExplicitNavigation(Transform TempTransform, string SelectedObj, int Index = 0, int TotalCount = 0)
	{
	}

	private void AddSelectScrollComponent(GameObject selectableGameobject, float TotalCount, float RowID)
	{
	}

	private void AddIntoSelectableList(GameObject selectableGameobject, bool isAddIntoDefaultlist = false)
	{
	}
}
