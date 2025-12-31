using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class OnBoardingHelpPopup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003ConScreenAnim_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool isNextClick;

		public OnBoardingHelpPopup _003C_003E4__this;

		private Transform _003CcurrentScreen_003E5__2;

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
		public _003ConScreenAnim_003Ed__28(int _003C_003E1__state)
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

	public static OnBoardingHelpPopup Instance;

	[SerializeField]
	private GameObject screenContainer;

	[SerializeField]
	private GameObject Hand_ClickParent;

	[SerializeField]
	private GameObject[] LoadingScreenTemplate;

	private int currentPageCount;

	private List<EnumOnBoardingHelp> lstActiveTabs;

	[SerializeField]
	private Transform BottomButtonPanel;

	[SerializeField]
	private Animator cameraAnimtor;

	[SerializeField]
	private GameObject closeButtonIcon;

	[SerializeField]
	private Sprite whiteDOT;

	[SerializeField]
	private Sprite GreenDOT;

	[SerializeField]
	private Image[] dots;

	[SerializeField]
	private RectTransform imgLogo;

	[SerializeField]
	private GameObject _parrentTextMessage;

	[SerializeField]
	private float titleBounceAmplitude;

	private bool doOnce;

	private string previousScreenName;

	private bool isFirstTime;

	[SerializeField]
	private Transform nextbtn;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void InitializePopup()
	{
	}

	private void AutoClose()
	{
	}

	private void AnimateLucasRubyFunction()
	{
	}

	private void EnableClose()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void OnScreenStatusUpdatedEventFire(bool isStatus, string screenName)
	{
	}

	private void SelectFirstSelectable()
	{
	}

	public void onNextButtonClick(Transform thisObject)
	{
	}

	[IteratorStateMachine(typeof(_003ConScreenAnim_003Ed__28))]
	private IEnumerator onScreenAnim(bool isNextClick)
	{
		return null;
	}

	public void closeButton(Transform thisObject)
	{
	}

	private void showMaskLayer(int pageCount)
	{
	}

	private void UpdateDots()
	{
	}

	private void AnimateScreenElements(EnumOnBoardingHelp screenTab)
	{
	}

	private void AnimateBottomBox(Transform screenContent)
	{
	}

	private CanvasGroup GetOrAddCanvasGroup(Transform target)
	{
		return null;
	}

	private void AnimateElementFadeIn(Transform element, float duration = 0.3f)
	{
	}

	private void AnimateElementFadeOut(Transform element, float duration = 0.3f, Action onComplete = null)
	{
	}

	private void FadeOutScreenElements(EnumOnBoardingHelp screenTab, float duration = 0.3f, Action onComplete = null)
	{
	}

	public void onPreviousButtonclick(Transform thisObject)
	{
	}

	public void ButtonOnOff(int currentPageNo)
	{
	}

	private EnumOnBoardingHelp GetActiveTab(int TabIndex)
	{
		return default(EnumOnBoardingHelp);
	}

	public bool OnBackButton()
	{
		return false;
	}

	private bool IsSecondPageAvailable()
	{
		return false;
	}

	private void Object_Scale_Animation(Transform thisObject)
	{
	}

	public void ForEditorLocalization()
	{
	}
}
