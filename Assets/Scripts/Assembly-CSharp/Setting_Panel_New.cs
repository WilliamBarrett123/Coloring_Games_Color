using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class Setting_Panel_New : MonoBehaviour
{
	public enum ScreenList
	{
		Home = 0,
		Settings = 1,
		Shop = 2,
		Youtube = 3,
		KidsApp = 4,
		ParentApps = 5,
		Worksheets = 6
	}

	[Serializable]
	private class scrrenWisePanel
	{
		public string ScreenName;

		public List<GameObject> lstCurrentPanel;
	}

	[CompilerGenerated]
	private sealed class _003CShowNativeReviewAfterDelay_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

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
		public _003CShowNativeReviewAfterDelay_003Ed__23(int _003C_003E1__state)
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
	private sealed class _003CshowRateUsAutoLaunch_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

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
		public _003CshowRateUsAutoLaunch_003Ed__22(int _003C_003E1__state)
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

	public static Setting_Panel_New Instance;

	public ScreenList currentActiveScreen;

	[SerializeField]
	private List<scrrenWisePanel> lstScreenViseObject;

	[SerializeField]
	private Transform ClickRingAnimation;

	[SerializeField]
	private Transform TabSelection;

	[SerializeField]
	private Transform MainSelectionPanel;

	[SerializeField]
	private AudioClip topPanelClick;

	private Camera mainCamera;

	private int NextDisplayShopCount;

	private int TotalTimeShowShopCount;

	public GameObject BtnAd;

	[SerializeField]
	private AudioSource _audioSource;

	public bool IsSettingScreen;

	private Canvas _canvas;

	private Vector3 currPos;

	private Transform ParticleObj;

	private Transform homedisable;

	private Transform homeenable;

	private Text txtName;

	private string PanelName;

	private float Multiplayer;

	private Color tochangeColor;

	private Outline outline;

	private int index;

	private int Count;

	private RectTransform thisTransform;

	private bool isRequestedForDownloadBanner;

	private bool AllowInput;

	private bool isDefaultOpen;

	[SerializeField]
	private GameObject HomeContent;

	[SerializeField]
	private GameObject SettingContent;

	[SerializeField]
	private GameObject ParentContent;

	[SerializeField]
	private GameObject WorkSheetContent;

	[SerializeField]
	private Transform ButtonHome;

	[SerializeField]
	private Transform ButtonSetting;

	[SerializeField]
	private Transform ButtonParent;

	[SerializeField]
	private Transform ButttonWorksheet;

	public bool allowReview;

	private void Awake()
	{
	}

	private void selectDisplayTab(ScreenList name = ScreenList.Home)
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void UpdateUIForAndroidAuto()
	{
	}

	private void EnableDisableParentApps()
	{
	}

	private void CheckReviewConditions()
	{
	}

	[IteratorStateMachine(typeof(_003CshowRateUsAutoLaunch_003Ed__22))]
	private IEnumerator showRateUsAutoLaunch(float delay)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CShowNativeReviewAfterDelay_003Ed__23))]
	public IEnumerator ShowNativeReviewAfterDelay(float delay = 0f)
	{
		return null;
	}

	private void OnDisable()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	private void DisplayOtherPopupOnScreen()
	{
	}

	private void CheckForDisplayShopScreenPopup()
	{
	}

	public void showEnjoyGamePopup()
	{
	}

	private void StarRatingAfterDelay()
	{
	}

	public void BtnClickRingParticle()
	{
	}

	private void TopPanelHightLightAnimation(Transform MainObject, bool isOpen, bool isDefault)
	{
	}

	private Color PanelColorCode(string name)
	{
		return default(Color);
	}

	private Color ClickRingColorCode(ScreenList name)
	{
		return default(Color);
	}

	public void OpenCloseTabSelectionDetails(ScreenList currentScreen, bool isOpen, bool isDefault)
	{
	}

	public void onButtonClickSoundForSetting()
	{
	}

	public void TapOnTopObjectToScreenChanges(Transform thisTransform)
	{
	}

	public void onCloseButtonPressed(GameObject thisGameObject)
	{
	}

	private void Close()
	{
	}

	public void RequestForDownloadBannerBundle()
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	public void DeviceBackCall()
	{
	}

	public void HeaderButtonClick(Transform transform)
	{
	}

	private void AdjustBottomPanelContent(Transform transform)
	{
	}

	private void AdjustTopPanel(Transform transform)
	{
	}

	public void ScaleAnimation(Transform thisTransform, Action<bool> callback = null)
	{
	}

	public void RateUSCallFrom5Star()
	{
	}
}
