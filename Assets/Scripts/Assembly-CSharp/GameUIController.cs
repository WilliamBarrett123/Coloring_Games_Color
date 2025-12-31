using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using PaintCraft.Controllers;
using SimplySVG;
using UnityEngine;
using UnityEngine.Networking;

public class GameUIController : MonoBehaviour
{
	public enum NEXTOPEN_PARENTSHARESCREEN
	{
		SettingScreen = 0,
		NativeShare = 1,
		otherScreen = 2,
		MoreApps = 3,
		WhyItsFree = 4,
		OurStory = 5,
		OurStoryHelp = 6,
		ShopScreen = 7,
		ShopScreen_Tshirt = 8,
		ShopStoreBook = 9,
		SelectLangugage = 10,
		GamePlayShareContent_Delete = 11,
		GamePlayShareContent_Share = 12,
		GamePlayShareContent_Print = 13,
		ArtGalleryDisplayImage_Share = 14,
		ArtGalleryDisplayImage_Print = 15,
		Home = 16,
		PlayStore = 17,
		YoutubeRedirect = 18,
		HomeYoutubeVedio = 19,
		LucasAndFrineds = 20,
		DownloadImageBundle_1 = 21,
		DownloadImageBundle_2 = 22,
		DownloadImageBundle_3 = 23,
		DownloadImageBundle_4 = 24,
		WoodenToyStore = 25,
		AboutUsReview = 26
	}

	public enum GameModeType
	{
		TapToFill = 0,
		FillColors = 1,
		BlankSheet = 2,
		GlowMode = 3,
		ColorsByNumbers = 4
	}

	[CompilerGenerated]
	private sealed class _003CCloseCamera_003Ed__123 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameUIController _003C_003E4__this;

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
		public _003CCloseCamera_003Ed__123(int _003C_003E1__state)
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
	private sealed class _003CCloseColorPageMode_003Ed__183 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameUIController _003C_003E4__this;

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
		public _003CCloseColorPageMode_003Ed__183(int _003C_003E1__state)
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
	private sealed class _003CDestroyColorPage_003Ed__186 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CDestroyColorPage_003Ed__186(int _003C_003E1__state)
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
	private sealed class _003CDestroySVGPrefabAfterDelay_003Ed__182 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject SVGPrefab;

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
		public _003CDestroySVGPrefabAfterDelay_003Ed__182(int _003C_003E1__state)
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
	private sealed class _003CEnableGameplayClose_003Ed__185 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CEnableGameplayClose_003Ed__185(int _003C_003E1__state)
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
	private sealed class _003CLoadColoringPage_003Ed__181 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CLoadColoringPage_003Ed__181(int _003C_003E1__state)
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
	private sealed class _003CLucasColorPageCompleted_003Ed__184 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CLucasColorPageCompleted_003Ed__184(int _003C_003E1__state)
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
	private sealed class _003CPostUserFeedback_003Ed__129 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string feedback;

		public string language;

		private UnityWebRequest _003Cwww_003E5__2;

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
		public _003CPostUserFeedback_003Ed__129(int _003C_003E1__state)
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
	private sealed class _003CRainBowAnimation_003Ed__116 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameUIController _003C_003E4__this;

		public bool isStartGamePlay;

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
		public _003CRainBowAnimation_003Ed__116(int _003C_003E1__state)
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

	public float NotchDifference;

	public static bool BothSideNotch;

	public static Themes ActiveTheme;

	public static bool deviceIsChromeBook;

	public static bool chormeBookhasPen;

	public static bool Show5ColorEvent;

	public static bool NewPixelImagesEvent;

	public bool isPixelMode;

	public static bool wasForceFullyEnded;

	public static bool AllowForceEnd;

	public bool UsingPen;

	public static float BrushSize;

	public static bool BrushSizeReset;

	public static int FrameSkipCounter;

	public static bool BrushReset;

	public static GameUIController Instance;

	public static bool WaitForColorPopUp;

	public static bool ColorPagesLoadingCompleted;

	public bool NewOurStoryAlternate;

	public Canvas UICanvas;

	public Canvas ToastMessage;

	public Canvas GamePlayCanvas;

	public Camera mainCamera;

	public Camera OtherCamera;

	private static readonly List<string> WaterWowChristmasImagesIds;

	public List<string> PictureNameList;

	public CanvasController PaintCraftCanvas;

	public bool IsFromSelectPictureScreen;

	public string playedImageDirectoryname;

	public string colorBynumberDirectoryname;

	public string waterWowDirectoryname;

	public string waterWowCompletedDirectoryname;

	public string CompletedImageDirectoryname;

	public int SelectedPictureId;

	public bool Islevelcompleted;

	public List<Sprite> halfCompletedImgOtherModeList;

	public List<Sprite> halfCompletedImgNumberModeList;

	public List<ImageData> imageDataList;

	public List<ImageData> colorByNumberImageDataList;

	public List<ImageData> blanksheetImageDataList;

	public List<ImageData> glowImageDataList;

	public List<ImageData> waterWowimageDataList;

	public bool IsArtGalleryScrolled;

	public GameObject ReportTranslationToast;

	public bool isGameplayLocalize;

	public static bool isAmazonStoreSubmission;

	public static bool isNewLanguage;

	public static bool _SwitchPositionLucasRoom;

	public static bool isLucasRoomSwitchanimation;

	public static bool isNotchDevice;

	[NonSerialized]
	public float SrollMargin;

	private static string[] searchPaths;

	public List<string> completedImageData;

	public string ShopUrlToRedirect;

	public NEXTOPEN_PARENTSHARESCREEN NextOpen_ParentShareScreen;

	[HideInInspector]
	public int gameMode;

	[HideInInspector]
	public string gameModeName;

	[HideInInspector]
	public static string RateUsURL;

	[HideInInspector]
	public Vector3 Vector3One;

	[HideInInspector]
	public Vector3 Vector3Zero;

	public string CurrentModeType;

	public bool DoNeedToCallPostRendere;

	public bool SaveDataOfImages;

	public bool IsDirectFromMode;

	public Transform Rainbow_Animation;

	private string OtherModeData_XML_Name;

	private string WaterWowMode_XML_Name;

	private XDocument xdoc_OtherModeData;

	private XDocument xdoc_OtherModeData_1;

	public string IsFromWhichMode;

	public bool doshowHandClickInsetting;

	public bool isLocalizeHandler;

	public bool ISLucasRoomFriedsLaunch;

	public bool ISLucasRoomFamilyLaunch;

	public bool IsAboutScreen;

	public GameModeType gameModeType;

	private static string _PersistentPath;

	private static CultureInfo _cultureInfo;

	public static string[] globalSettingsAssetPaths;

	public Texture2D _texture2d;

	public static GlobalSettings current;

	private bool alreadycheck;

	private WaitForSeconds _Delay1;

	private WaitForSeconds _Delay2;

	public Transform gameplayCloseTransform_UI;

	public Canvas ExitToast;

	[HideInInspector]
	public bool IsSliderCall;

	private Animator anim;

	private int index;

	private string colorbyNumernamecsv;

	private string otherModecsv;

	private string str;

	private List<string> FunPaintAndColorFillBundleList;

	private List<string> ColorsbyNumbersBundleList;

	private List<string> WaterWowBundleList;

	private static float _value;

	public static float storageReuiredLucasGarden;

	public static float storageReuiredModeBundle;

	public static string colorPagesDirectoryName;

	public List<ImageData> colorPagesImageDataList;

	public string SelectedColorPagesImageName;

	public bool ColorModeCompleted;

	public static bool IsSpeechAvailable => false;

	public static string GetCurrentDisplayTime => null;

	public static bool isSpeechAvailable => false;

	public static string PersistentPath => null;

	public static bool IsOurstoryVideoEnable => false;

	public static bool isShortOurStory => false;

	public static bool IsMainScreenOurstoryEnable => false;

	public static bool IsMessageForAdultsEnable => false;

	public static bool IsFullContentOurStory => false;

	public static bool ISForParentsAvilable => false;

	public static bool IsInspringTextAvailable => false;

	public static bool IsToyModuleEnable => false;

	public static bool WoodenToyButtonVisibility => false;

	public static event Action onParticleDespawner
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

	public static List<string> StringToListConvert(string str, char seperator)
	{
		return null;
	}

	public static string ListToStringConvert(List<string> lstNew, char seperator)
	{
		return null;
	}

	public void DeleteSpecificImages()
	{
	}

	public void adjustmainmenualpha(float alpha)
	{
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void ResolutionChange(Vector2 size)
	{
	}

	private void OnDisable()
	{
	}

	private void ManageChristmasImagesOrder()
	{
	}

	private void Start()
	{
	}

	private void SetRateUsURL()
	{
	}

	public void SpawnLanguageButtonForDebugBuild()
	{
	}

	public bool isArabicLang(Locale locale)
	{
		return false;
	}

	public bool isDirectoryCheck(string DirName)
	{
		return false;
	}

	public void AddImageCompletedDataInXml(string SelectedImageName, bool Isremoved = false)
	{
	}

	public void UpdateWaterWowModeDateInxml(string SelectedImageName)
	{
	}

	public XDocument CreateXMl(XDocument xdoc, string xmlName, string resourcePath)
	{
		return null;
	}

	public int CheckIsHelpAvailable(string OtherHelp = "")
	{
		return 0;
	}

	[IteratorStateMachine(typeof(_003CRainBowAnimation_003Ed__116))]
	public IEnumerator RainBowAnimation(bool isStartGamePlay = true)
	{
		return null;
	}

	public bool OnBackButton()
	{
		return false;
	}

	private void ShowExitToast()
	{
	}

	private void HideExitToast()
	{
	}

	public void setGameModeAndName(string modeName)
	{
	}

	[IteratorStateMachine(typeof(_003CCloseCamera_003Ed__123))]
	public IEnumerator CloseCamera()
	{
		return null;
	}

	public bool isInternetAvailable()
	{
		return false;
	}

	public void ParticleDespawnerCalled()
	{
	}

	public void postuserfeedback(string feedback, string language)
	{
	}

	public Animator SpwanHelpContent(bool isDestoryLayer = true)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CPostUserFeedback_003Ed__129))]
	public IEnumerator PostUserFeedback(string feedback, string language)
	{
		return null;
	}

	public void ShowReportTranslationToast(bool isNetworkError = false)
	{
	}

	public void DisableReportTranslationToast()
	{
	}

	public bool CheckIfAnyimageCompleted()
	{
		return false;
	}

	public void Object_Scale_Animation(Transform thisTransform, float SetDelay = 0f)
	{
	}

	public void Popup_Open_Delay(Transform thisTransform, float SetDelay = 0.5f, Action<bool> callback = null)
	{
	}

	private void AddImageDataInList()
	{
	}

	private void AddOtherModeData(string Dir, List<ImageData> DataList)
	{
	}

	private void AddLevelCompleteData(List<ImageData> DataList, string FileName)
	{
	}

	private void LoadImageFromPath(string Path, bool IscolorByNumber, bool IsWaterWow = false)
	{
	}

	private void ClearImageAfterSomeTimes()
	{
	}

	public string GetCurrentTime()
	{
		return null;
	}

	private string GetStringafterSplit(string time)
	{
		return null;
	}

	public DateTime UnixTimeStampToDateTime(string str_unixTimeStamp)
	{
		return default(DateTime);
	}

	private string getunixsecond()
	{
		return null;
	}

	private void SetFullCompletedImageLast()
	{
	}

	private void ReadXmlAndAddDatatolist()
	{
	}

	private void AddDataToWaterWowXML(int start, int end)
	{
	}

	public void UpdateFunPaintAndColorFillImageData(bool status = false, int defaultValue = -1)
	{
	}

	public void UpdateColorbyNumbersImageData(bool status = false, int defaultValue = -1)
	{
	}

	public void UpdateWaterWowImageData(bool status = false, int defaultValue = -1)
	{
	}

	public static float FloatParseHandle(string str)
	{
		return 0f;
	}

	public static bool IsHindiLikeLanguage()
	{
		return false;
	}

	public static bool ISRunningLowMemory(float requiredSpace)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CLoadColoringPage_003Ed__181))]
	public IEnumerator LoadColoringPage()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CDestroySVGPrefabAfterDelay_003Ed__182))]
	public IEnumerator DestroySVGPrefabAfterDelay(GameObject SVGPrefab)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CCloseColorPageMode_003Ed__183))]
	public IEnumerator CloseColorPageMode()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CLucasColorPageCompleted_003Ed__184))]
	public IEnumerator LucasColorPageCompleted()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CEnableGameplayClose_003Ed__185))]
	public IEnumerator EnableGameplayClose()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CDestroyColorPage_003Ed__186))]
	public IEnumerator DestroyColorPage(GameObject go)
	{
		return null;
	}

	private void AddColorPagesImageDataInList()
	{
	}

	private void LoadColorPagesDataFromCSV()
	{
	}

	public bool OnColorPagesButton()
	{
		return false;
	}
}
