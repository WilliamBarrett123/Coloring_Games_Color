using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ParentSectionScript : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003COnStringMatch_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ParentSectionScript _003C_003E4__this;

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
		public _003COnStringMatch_003Ed__43(int _003C_003E1__state)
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
	private sealed class _003CWrongPassword_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ParentSectionScript _003C_003E4__this;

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
		public _003CWrongPassword_003Ed__47(int _003C_003E1__state)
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

	private Transform container;

	private string cmprDigit;

	public Text RandomPassword;

	public Text RandomPassword_English;

	private Transform underLineContent;

	private string[] numberTxt;

	private GameObject backBtn;

	[SerializeField]
	private GameObject MoreLanguageBtn;

	[SerializeField]
	private GameObject BgBlackMoreApps;

	[SerializeField]
	private GameObject Loading1;

	[SerializeField]
	private GameObject Loading2;

	private string systemLanguage;

	[SerializeField]
	private GameObject[] passwordText;

	[SerializeField]
	private GameObject[] TextPassword;

	[SerializeField]
	private GameObject PasswordContent;

	[SerializeField]
	private RectTransform UserGuide;

	[SerializeField]
	private RectTransform UserGuide1;

	private int passwdCounter;

	private string combinedpassword;

	[SerializeField]
	private GameObject DefaulInput;

	[SerializeField]
	private GameObject NewInput;

	[SerializeField]
	private GameObject inputArea;

	[SerializeField]
	private GameObject btnLanguage;

	[HideInInspector]
	public bool isChildChange;

	[HideInInspector]
	public string txtCurrentOpenScreen;

	[SerializeField]
	private GameObject Lang_Help;

	[SerializeField]
	private Animator hand_click;

	[HideInInspector]
	private bool isMasswordMatch;

	[SerializeField]
	private Transform Father;

	[SerializeField]
	private Transform Mother;

	private float charPosY;

	private int GrownUpNumType;

	private void OnEnable()
	{
	}

	private void UpdateFatherMotherCanvas()
	{
	}

	private void FatherMotherPosUpdate()
	{
	}

	private void Reset()
	{
	}

	private void PlayClip(AudioClip CurrentClip)
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
	}

	private void ShowLangaugeHelp()
	{
	}

	private void checkforInputDisplay()
	{
	}

	private void SetEqutionForNew()
	{
	}

	private void SetPasswordOld()
	{
	}

	[IteratorStateMachine(typeof(_003COnStringMatch_003Ed__43))]
	private IEnumerator OnStringMatch()
	{
		return null;
	}

	public void OnInputBack()
	{
	}

	private void OnUserInput_TextChanged(int a)
	{
	}

	public void OnNumberClick(string num)
	{
	}

	[IteratorStateMachine(typeof(_003CWrongPassword_003Ed__47))]
	private IEnumerator WrongPassword()
	{
		return null;
	}

	public void OnCloseButtonPressed(GameObject thisGameObject)
	{
	}

	private void ClosePopup()
	{
	}

	private void OnApplicationFocus(bool focusStatus)
	{
	}

	public void SetSelectableObjectWithDelay()
	{
	}

	private void Update()
	{
	}
}
