using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class EditUserDetails : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CToastAlreadyAddText_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EditUserDetails _003C_003E4__this;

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
		public _003CToastAlreadyAddText_003Ed__12(int _003C_003E1__state)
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
	private InputField InputField;

	[SerializeField]
	private GameObject AlreadyAddText;

	[HideInInspector]
	public GameObject currentSelectObject;

	private string currentChildName;

	private bool isUpdateText;

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private char MyValidate(char charToValidate)
	{
		return '\0';
	}

	public void OnStartField(GameObject btnAddObj)
	{
	}

	public void OnInputFieldText(string textValue)
	{
	}

	public void OnADDBtnClick(GameObject thisGameObject)
	{
	}

	[IteratorStateMachine(typeof(_003CToastAlreadyAddText_003Ed__12))]
	private IEnumerator ToastAlreadyAddText()
	{
		return null;
	}

	public void OnCloseButtonPressed(GameObject thisGameObject)
	{
	}

	private void onClose()
	{
	}
}
