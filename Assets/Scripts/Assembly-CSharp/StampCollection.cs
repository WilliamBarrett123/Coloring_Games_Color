using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Spine;
using Spine.Unity;
using UnityEngine;

public class StampCollection : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDropStamp_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public StampCollection _003C_003E4__this;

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
		public _003CDropStamp_003Ed__27(int _003C_003E1__state)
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
	private sealed class _003CPlayClip_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float Delay;

		public StampCollection _003C_003E4__this;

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
		public _003CPlayClip_003Ed__28(int _003C_003E1__state)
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
	private sealed class _003CStart_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public StampCollection _003C_003E4__this;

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
		public _003CStart_003Ed__17(int _003C_003E1__state)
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
	private AudioClip StampSound;

	[SerializeField]
	private AudioClip StickerDropSound;

	[SerializeField]
	private SkeletonGraphic RabbitSpineSkeletonAnimation;

	private bool IsStempCollect;

	private int targetFingerId;

	private GameObject MainPanel;

	private GameObject SelectedStampObject;

	private GameObject StampHelp;

	private Transform StampParticles;

	private List<GameObject> ListOfStampObject;

	private Vector3 Vector3One;

	private Vector3 Vector3Zero;

	private XElement[] StampArray;

	[SerializeField]
	private List<Sprite> StampTopPictureList;

	[SerializeField]
	private List<Sprite> StampPictureList;

	private int IdleCount;

	private void OnEnable()
	{
	}

	private void onMusicChangeEvent()
	{
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__17))]
	private IEnumerator Start()
	{
		return null;
	}

	private int getRandomNumber(List<int> ignoreArrayValue, int startFrom, int endTo)
	{
		return 0;
	}

	private void SpineAnimation()
	{
	}

	private void SetRubyBack()
	{
	}

	private void EnableClickHint()
	{
	}

	private void SetStampsData()
	{
	}

	private void Update()
	{
	}

	private void OnTouchStart(Vector3 position, int fingerid)
	{
	}

	private GameObject ReturnClickedObjects(RaycastHit2D hit, Vector2 _touch, int fingerId)
	{
		return null;
	}

	private void OnDragObjectEnd(int fingerId)
	{
	}

	[IteratorStateMachine(typeof(_003CDropStamp_003Ed__27))]
	private IEnumerator DropStamp()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CPlayClip_003Ed__28))]
	private IEnumerator PlayClip(AudioClip CurrentClip, float Delay = 0f)
	{
		return null;
	}

	private void OnDisable()
	{
	}

	private void RabbitSpineSkeletonAnimation_Complete(TrackEntry TrackEntry)
	{
	}
}
