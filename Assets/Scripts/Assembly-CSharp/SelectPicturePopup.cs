using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using PaintCraft.Controllers;
using UnityEngine;
using UnityEngine.UI;

public class SelectPicturePopup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CEnableDeleteContent_003Ed__78 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SelectPicturePopup _003C_003E4__this;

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
		public _003CEnableDeleteContent_003Ed__78(int _003C_003E1__state)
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
	private sealed class _003CFillPictureListData_003Ed__57 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<ImageData> DataList;

		public SelectPicturePopup _003C_003E4__this;

		public bool OtherMode;

		private List<ImageData> _003CNewDataList_003E5__2;

		private int _003Ci_003E5__3;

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
		public _003CFillPictureListData_003Ed__57(int _003C_003E1__state)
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
	private sealed class _003COnPictureButton_003Ed__73 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SelectPicturePopup _003C_003E4__this;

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
		public _003COnPictureButton_003Ed__73(int _003C_003E1__state)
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
	private sealed class _003CStartMode_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SelectPicturePopup _003C_003E4__this;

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
		public _003CStartMode_003Ed__44(int _003C_003E1__state)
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
	[Header("GameObjects")]
	private GameObject DownloadButton_1;

	[SerializeField]
	[Header("GameObjects")]
	private GameObject DownloadButton_2;

	[Header("GameObjects")]
	[SerializeField]
	private GameObject DownloadButton_3;

	[Header("GameObjects")]
	[SerializeField]
	private GameObject DownloadButton_4;

	[SerializeField]
	private GameObject btnClose;

	[SerializeField]
	private GameObject btnSelectAll;

	[SerializeField]
	private GameObject btnDeleteContent;

	[SerializeField]
	private GameObject btnCloseContent;

	[SerializeField]
	[Header("Transforms")]
	private Transform Template;

	[SerializeField]
	[Header("Transforms")]
	private Transform ScrollContent;

	[Header("Transforms")]
	[SerializeField]
	private Transform plusIcon;

	[SerializeField]
	[Header("Transforms")]
	private Transform GlowplusIcon;

	[SerializeField]
	[Header("Transforms")]
	private Transform Template_other;

	[SerializeField]
	[Header("Transforms")]
	private Transform ArtGalleryButton;

	[SerializeField]
	[Header("Transforms")]
	private Transform DeleteContent;

	[SerializeField]
	[Header("Transforms")]
	private Transform DeleteButton;

	[Header("Transforms")]
	[SerializeField]
	private Transform selectAllButton;

	[Header("Transforms")]
	[SerializeField]
	private Transform HoldContent;

	[SerializeField]
	[Header("AudioClips")]
	private AudioClip ClickedSound;

	[Header("Texts")]
	[SerializeField]
	private Text titletxt;

	[Header("Public Data Members")]
	public string ModeType;

	[HideInInspector]
	public bool IsDeleteDialogOpen;

	[HideInInspector]
	public static SelectPicturePopup Instance;

	private CanvasController Canvas;

	private Transform PaintCraft;

	private string DirName;

	private string ArtGalleryDirName;

	private int deleteImgSelectedCount;

	private bool IsCloseCalled;

	private bool IsAnimCalled;

	private List<string> ChristmasList;

	[SerializeField]
	private Sprite TapSprite;

	[SerializeField]
	private Sprite NumberSprite;

	[SerializeField]
	private Sprite WaterWowSprite;

	public static string currentDownload;

	private int j;

	private WaitForSeconds _delay1;

	private List<ImageData> _MainDataList;

	private bool _MainisOtherMode;

	private int defaultcontentcount;

	private int endcount;

	private int startCount;

	private int currentstartcount;

	private int totalcount;

	private int PictureNameCount;

	private int PictureIconCount;

	private bool dostopObserverscroll;

	private Transform Handhelp_mode3_4;

	private float lastscrollvalue;

	private float velocity;

	private float CurrentScrollValue;

	private ScrollRect _scrollRect;

	private RectTransform _scrollRectTransfrom;

	private void AdjustUIOnBundleDownload(AssetInfo _bundle)
	{
	}

	private void ResetValues()
	{
	}

	private void ResolutionChange(Vector2 size)
	{
	}

	private void SetImageForDownload1Icon()
	{
	}

	private void OnEnable()
	{
	}

	private void AssetDownloadProgress(AssetInfo _AssetInfo)
	{
	}

	private void CallLionSpineAnimation()
	{
	}

	public void OnDownloadButtonClick(Transform _transform)
	{
	}

	private void Start()
	{
	}

	[IteratorStateMachine(typeof(_003CStartMode_003Ed__44))]
	private IEnumerator StartMode()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CFillPictureListData_003Ed__57))]
	private IEnumerator FillPictureListData(List<ImageData> DataList, bool OtherMode = false)
	{
		return null;
	}

	public bool OnBackButton()
	{
		return false;
	}

	private void SetContent(int i, List<ImageData> DataList, bool IsotherMode)
	{
	}

	private bool IsNewImagesForColorByNumber(string ImageName)
	{
		return false;
	}

	private bool IsNewImagesForWaterWow(string ImageName)
	{
		return false;
	}

	private bool IsSpecialImages(string ImageName)
	{
		return false;
	}

	private void SpawnPlusObj()
	{
	}

	private void SpwanHelpContent(Transform Obj)
	{
	}

	private void ObserveScreenOnScroll()
	{
	}

	public void OnPictureButtonClick(Transform PressedButton)
	{
	}

	[IteratorStateMachine(typeof(_003COnPictureButton_003Ed__73))]
	private IEnumerator OnPictureButton()
	{
		return null;
	}

	public void OnCloseButtonPressed(Transform thisGameObject)
	{
	}

	private void ClosePopup()
	{
	}

	private void PlayClickedSound(AudioClip Clip)
	{
	}

	private void OnDisable()
	{
	}

	[IteratorStateMachine(typeof(_003CEnableDeleteContent_003Ed__78))]
	private IEnumerator EnableDeleteContent()
	{
		return null;
	}

	public void OnMainDeleteButtonPressed(Transform PressedButton)
	{
	}

	public void OnDeleteImgButtonPressed(Transform PressedButton)
	{
	}

	private void OnDeleteImg()
	{
	}

	public void OnDeleteImgYesButtonPressed()
	{
	}

	private void RemoveImageFromList(List<ImageData> Datalist, string ImageName)
	{
	}

	public void OnDeleteImgNoButtonPressed(Transform PressedButton)
	{
	}

	private void OnDeleteNoButtonPressed()
	{
	}

	public void OnSelectAllButtonPressed(GameObject Obj)
	{
	}

	public void OnDeletePointerDown()
	{
	}

	public void OnDeletePointerUp()
	{
	}

	public void RemoveFromSelectableList()
	{
	}

	private void AddSelectableInListForNavigation()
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
