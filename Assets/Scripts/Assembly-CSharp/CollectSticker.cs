using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class CollectSticker : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CBottomBoardUp_003Ed__38 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CollectSticker _003C_003E4__this;

		private int _003CisStickerHint_003E5__2;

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
		public _003CBottomBoardUp_003Ed__38(int _003C_003E1__state)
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
	private sealed class _003CPlayClip_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float Delay;

		public CollectSticker _003C_003E4__this;

		public AudioClip CurrentClip;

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
		public _003CPlayClip_003Ed__48(int _003C_003E1__state)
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
	private sealed class _003CStart_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CollectSticker _003C_003E4__this;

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
		public _003CStart_003Ed__27(int _003C_003E1__state)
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
	private sealed class _003CStickerCompleteParticle_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CollectSticker _003C_003E4__this;

		public GameObject target;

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
		public _003CStickerCompleteParticle_003Ed__47(int _003C_003E1__state)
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
	private SkeletonGraphic RabbitSpineSkeletonAnimation;

	[SerializeField]
	private Transform ParentObj;

	[SerializeField]
	private Transform stickerParent;

	private Transform stickerTrail;

	private Transform PreviosStickerParticles;

	private GameObject target;

	private GameObject stickerHint;

	private bool isMouseDrag;

	private int finger_ID;

	private Vector3 offset;

	private bool TriggerEnter;

	private bool isHelpLevel;

	private bool isShowHelpInScreen;

	[Header("Sound - Sticker :")]
	[SerializeField]
	private AudioClip DropRightSound;

	[SerializeField]
	[Header("Sound - Sticker :")]
	private AudioClip Rabbitlaugh;

	[SerializeField]
	[Header("Sound - Sticker :")]
	private AudioClip StickerDustSound;

	private Vector3 Vector3One;

	private Vector3 Vector3Zero;

	[SerializeField]
	private Transform clone_Sticker;

	[SerializeField]
	private Transform backGround_bottom;

	[SerializeField]
	private List<Sprite> StickerImageList;

	[SerializeField]
	private Button btnNext;

	[SerializeField]
	private Button btnPrevious;

	private float nextMinVal;

	private float scrollContentSize;

	private int Counter;

	private void OnTriggerEnter2D(Collider2D other)
	{
	}

	private void OnTriggerExit2D(Collider2D other)
	{
	}

	private void OnEnable()
	{
	}

	private void onMusicChangeEvent()
	{
	}

	private void StickerCollectScreenRabit()
	{
	}

	private void RubbyAnimationsCompleteCallbacks(TrackEntry entry)
	{
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__27))]
	private IEnumerator Start()
	{
		return null;
	}

	private int getRandomNumber(List<int> ignoreArrayValue, int startFrom, int endTo)
	{
		return 0;
	}

	private void SetStickersData()
	{
	}

	public void OnNextButtonClick(Transform thisTransform)
	{
	}

	public void OnPreviousButtonClick(Transform thisTransform)
	{
	}

	private void setButtonVisibility()
	{
	}

	[IteratorStateMachine(typeof(_003CBottomBoardUp_003Ed__38))]
	private IEnumerator BottomBoardUp()
	{
		return null;
	}

	private void ShowHelpAnimation()
	{
	}

	private void onUserTouchBegan(Vector3 touchPos)
	{
	}

	private void onUserTouchEnd()
	{
	}

	private void Update()
	{
	}

	private GameObject ReturnClickedObjects(out RaycastHit2D hit, Touch _touch)
	{
		hit = default(RaycastHit2D);
		return null;
	}

	private GameObject ReturnClickedObject(out RaycastHit2D hit)
	{
		hit = default(RaycastHit2D);
		return null;
	}

	private void OnApplicationFocus()
	{
	}

	private void FOCUS()
	{
	}

	[IteratorStateMachine(typeof(_003CStickerCompleteParticle_003Ed__47))]
	private IEnumerator StickerCompleteParticle(GameObject target)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CPlayClip_003Ed__48))]
	private IEnumerator PlayClip(AudioClip CurrentClip, float Delay = 0f)
	{
		return null;
	}

	private void OnDisable()
	{
	}
}
