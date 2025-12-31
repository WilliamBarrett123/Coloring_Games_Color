using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class StackManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003COnselectPicBack_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public StackManager _003C_003E4__this;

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
		public _003COnselectPicBack_003Ed__30(int _003C_003E1__state)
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

	public static StackManager Instance;

	private Stack<GameObject> GameWindowStack;

	[SerializeField]
	private PrespawedScreen[] prespawedScreens;

	[SerializeField]
	private GameObject CharacterIntro;

	[SerializeField]
	private GameObject onBoardingScreen;

	private PrespawedScreen SpawingScreenData;

	private GameObject currentScreen;

	private PrespawedScreen removingScreenData;

	private WaitForSeconds _Delay2;

	public static event Action<bool, string> OnScreenStatusUpdatedEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void OnDisable()
	{
	}

	public GameObject PopScreeen()
	{
		return null;
	}

	public void OpenRateUS()
	{
	}

	public float GetOSVersion()
	{
		return 0f;
	}

	public bool isInternetAvailable()
	{
		return false;
	}

	public GameObject PeekScreen()
	{
		return null;
	}

	public void PushScreen(GameObject PushObject)
	{
	}

	public GameObject SpawnUIScreen(string _screenName, bool doRequireLoading = false, bool setUIParent = true)
	{
		return null;
	}

	public GameObject SpawnUIScreen(string _screenName, bool doRequireLoading, float loadTime, bool setUIParent = true)
	{
		return null;
	}

	public void ReleaseAllMemeory()
	{
	}

	public GameObject SpawnPrefabFromResources(string path, bool setUIParent = false, Transform localTransform = null, bool SpawnIfDuplicate = false)
	{
		return null;
	}

	private void MainScreenEnable()
	{
	}

	public void OnBackButtonPressed(bool ignoreTouch = false)
	{
	}

	private void DestroyScreen()
	{
	}

	private PrespawedScreen GetPrespawnedScreenData(GameObject _screenObject)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003COnselectPicBack_003Ed__30))]
	public IEnumerator OnselectPicBack()
	{
		return null;
	}

	public bool doAllowPerformBack(GameObject _window)
	{
		return false;
	}

	public void SetAlphaOfTheOtherScreen(float Alpha)
	{
	}

	public void ShowReportTranslationToast(bool isNetworkError = false)
	{
	}

	private void DisableReportTranslationToast()
	{
	}

	public string GetPeekScreenName()
	{
		return null;
	}

	public void MainScreenButtonsAnimtionOnEnable()
	{
	}

	public void MainScreenButtonsAnimtionOnDisable()
	{
	}
}
