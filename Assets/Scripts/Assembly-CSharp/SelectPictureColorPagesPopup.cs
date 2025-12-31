using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class SelectPictureColorPagesPopup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CFillPictureListData_003Ed__42 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<ImageData> DataList;

		public SelectPictureColorPagesPopup _003C_003E4__this;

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
		public _003CFillPictureListData_003Ed__42(int _003C_003E1__state)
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
	private sealed class _003CStartMode_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SelectPictureColorPagesPopup _003C_003E4__this;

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
		public _003CStartMode_003Ed__29(int _003C_003E1__state)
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
	private GameObject btnClose;

	[SerializeField]
	[Header("Transforms")]
	private Transform Template;

	[SerializeField]
	[Header("Transforms")]
	private Transform ScrollContent;

	[SerializeField]
	[Header("Transforms")]
	private Transform plusIcon;

	[Header("Transforms")]
	[SerializeField]
	private Transform GlowplusIcon;

	[Header("Transforms")]
	[SerializeField]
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

	[SerializeField]
	[Header("Transforms")]
	private Transform selectAllButton;

	[SerializeField]
	[Header("Transforms")]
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
	public static SelectPictureColorPagesPopup Instance;

	private string DirName;

	private string ArtGalleryDirName;

	private int deleteImgSelectedCount;

	private bool IsCloseCalled;

	private bool IsAnimCalled;

	[SerializeField]
	private Sprite TapSprite;

	[SerializeField]
	private Sprite NumberSprite;

	[SerializeField]
	private Sprite WaterWowSprite;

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

	private Transform Handhelp_ColoringPages;

	private float lastscrollvalue;

	private float velocity;

	private float CurrentScrollValue;

	private ScrollRect _scrollRect;

	private RectTransform _scrollRectTransfrom;

	private bool isLoadingGame;

	private void ResetValues()
	{
	}

	private void ResolutionChange(Vector2 size)
	{
	}

	private void OnEnable()
	{
	}

	private void CallLionSpineAnimation()
	{
	}

	private void Start()
	{
	}

	[IteratorStateMachine(typeof(_003CStartMode_003Ed__29))]
	private IEnumerator StartMode()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CFillPictureListData_003Ed__42))]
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

	private void SpwanHelpContent(Transform Obj)
	{
	}

	private void ObserveScreenOnScroll()
	{
	}

	public void OnPictureButtonClick(Transform PressedButton)
	{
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

	private void RemoveImageFromList(List<ImageData> Datalist, string ImageName)
	{
	}

	public void OnDeleteImgNoButtonPressed(Transform PressedButton)
	{
	}

	private void OnDeleteNoButtonPressed()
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
