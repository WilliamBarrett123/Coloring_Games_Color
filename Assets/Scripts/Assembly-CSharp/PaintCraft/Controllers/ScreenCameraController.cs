using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using PaintCraft.Tools;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.Serialization;

namespace PaintCraft.Controllers
{
	public class ScreenCameraController : MyInputController
	{
		[CompilerGenerated]
		private sealed class _003CCallBeginLineAfterDelay_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ScreenCameraController _003C_003E4__this;

			public Vector2 inputPosition;

			public Vector2 ClickedPos;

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
			public _003CCallBeginLineAfterDelay_003Ed__27(int _003C_003E1__state)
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
		private sealed class _003CStart_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ScreenCameraController _003C_003E4__this;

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
			public _003CStart_003Ed__14(int _003C_003E1__state)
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

		public LineConfig LineConfig;

		public bool ZoomOnMouseScroll;

		[FormerlySerializedAs("CameraBounds")]
		public CameraSizeHandler CameraSize;

		private RaycastHit2D hitInfo;

		private List<int> TouchIdList;

		[SerializeField]
		private RectTransform board;

		private bool isinitdone;

		private bool allowInput;

		private bool beginpassed;

		private bool BeginLineCalled;

		private Vector3 worldPosition;

		public Camera Camera { get; private set; }

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void InputAllowStatus(bool status)
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__14))]
		private IEnumerator Start()
		{
			return null;
		}

		public void SetUpCameraSize()
		{
		}

		private bool IsAnyPointerOverGameObject()
		{
			return false;
		}

		private void LateUpdate()
		{
		}

		private void HandleZoomOnScroll()
		{
		}

		public void IOSPenTouch(PenState state, Vector2 pos)
		{
		}

		private bool HandleTouch()
		{
			return false;
		}

		public void ClearTouchList()
		{
		}

		private void HandleMouseEvents()
		{
		}

		[IteratorStateMachine(typeof(_003CCallBeginLineAfterDelay_003Ed__27))]
		private IEnumerator CallBeginLineAfterDelay(LineConfig lineConfig, int lineId, Vector2 inputPosition, Vector2 ClickedPos, bool interactionAllowCheck = false, bool isFromCanvas = false)
		{
			return null;
		}

		public override bool DontAllowInteraction(Vector2 worldPosition)
		{
			return false;
		}

		private Vector3 GetWorldPosition(Vector2 screenPosition)
		{
			return default(Vector3);
		}

		private GameObject ReturnTouchObject(out RaycastHit2D hit, UnityEngine.InputSystem.EnhancedTouch.Touch _touch)
		{
			hit = default(RaycastHit2D);
			return null;
		}

		private GameObject ReturnClickedObject(out RaycastHit2D hit)
		{
			hit = default(RaycastHit2D);
			return null;
		}

		private GameObject ReturnPatternClickedObject(out RaycastHit2D hit)
		{
			hit = default(RaycastHit2D);
			return null;
		}

		private GameObject ReturnPatternClickedObjectTouch(out RaycastHit2D hit, UnityEngine.InputSystem.EnhancedTouch.Touch _touch)
		{
			hit = default(RaycastHit2D);
			return null;
		}
	}
}
