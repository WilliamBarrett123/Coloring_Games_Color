using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NewOurStoryScreen : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	[CompilerGenerated]
	private sealed class _003CFadeScreen_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NewOurStoryScreen _003C_003E4__this;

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
		public _003CFadeScreen_003Ed__47(int _003C_003E1__state)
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
	private sealed class _003CGetScrollData_003Ed__41 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NewOurStoryScreen _003C_003E4__this;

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
		public _003CGetScrollData_003Ed__41(int _003C_003E1__state)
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
	private sealed class _003CStartAutoScroll_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public NewOurStoryScreen _003C_003E4__this;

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
		public _003CStartAutoScroll_003Ed__63(int _003C_003E1__state)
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

	public static NewOurStoryScreen Instance;

	public bool isComeFromSetting;

	private int CurrentPage;

	[SerializeField]
	private GameObject leftPanel;

	[SerializeField]
	private GameObject rightPanel;

	[SerializeField]
	private GameObject btn_share;

	[SerializeField]
	private GameObject btn_yt;

	[SerializeField]
	private GameObject btn_msg;

	[SerializeField]
	private GameObject txt_Dave;

	[SerializeField]
	private GameObject PageContent;

	[SerializeField]
	private GameObject Page1_up_text;

	[SerializeField]
	private GameObject page1_story_text;

	[SerializeField]
	private GameObject screen1;

	[SerializeField]
	private GameObject screen2;

	private float obj_1;

	private float obj_2;

	private float obj_3;

	private float obj_4;

	[SerializeField]
	private GameObject handle;

	[SerializeField]
	private GameObject scroll1;

	[SerializeField]
	private GameObject scroll2;

	[SerializeField]
	private GameObject page1_uptext1;

	[SerializeField]
	private GameObject page1_uptxt2;

	[SerializeField]
	private GameObject page1_topPanel;

	[SerializeField]
	private GameObject screen2_page;

	[SerializeField]
	private GameObject content2;

	[SerializeField]
	private GameObject bottom_txt;

	[SerializeField]
	private GameObject page1_dot;

	[SerializeField]
	private GameObject page2_dot;

	[SerializeField]
	private GameObject page3_dot;

	[SerializeField]
	private GameObject page4_dot;

	public bool iswrappingfixrequired;

	private bool isdown;

	private bool isleftpanel;

	private bool allowScrollMove;

	public Scrollbar _scrollbarPoint;

	public ScrollRect scroll;

	private bool isAllowScroll;

	private Vector3 touchStartPos;

	private Vector3 touchEndPos;

	private int finger_ID;

	private void Awake()
	{
	}

	public void OnEnable()
	{
	}

	private void ResolutionChangeEvent(Vector2 size)
	{
	}

	private void Start()
	{
	}

	public void OnYoutubeButtonClick(GameObject currentButton)
	{
	}

	[IteratorStateMachine(typeof(_003CGetScrollData_003Ed__41))]
	private IEnumerator GetScrollData()
	{
		return null;
	}

	public void GetRect(Vector2 current)
	{
	}

	public void ForceCurserMove()
	{
	}

	private void Fade(float endValue, float duration, TweenCallback onEnd)
	{
	}

	private void FadeIn(float duration)
	{
	}

	private void FadeOut(float duration)
	{
	}

	[IteratorStateMachine(typeof(_003CFadeScreen_003Ed__47))]
	private IEnumerator FadeScreen()
	{
		return null;
	}

	public void OnMessageButtonClick(GameObject currentButton)
	{
	}

	public void OnChangeObject(GameObject currentButton)
	{
	}

	public void onCloseButtonClick(GameObject currentButton)
	{
	}

	private void onClosePress()
	{
	}

	public void onShareButtonClick(GameObject currentButton)
	{
	}

	private void onNativeButtonPress()
	{
	}

	public void shareOurStory()
	{
	}

	public void onVideoBtnClick(Transform currentButton)
	{
	}

	private void ChangeFlag()
	{
	}

	public void PageAnimationMove(bool isdown)
	{
	}

	public void OnCurrentValuechanged(int current)
	{
	}

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void OnPointerUp(PointerEventData eventData)
	{
	}

	[IteratorStateMachine(typeof(_003CStartAutoScroll_003Ed__63))]
	private IEnumerator StartAutoScroll(float delay = 0f)
	{
		return null;
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	private void OnYoutubeButtonPost(GameObject currentButton)
	{
	}

	private void CheckForDirection()
	{
	}

	private void OnMessageButtonPost(GameObject currentButton)
	{
	}
}
