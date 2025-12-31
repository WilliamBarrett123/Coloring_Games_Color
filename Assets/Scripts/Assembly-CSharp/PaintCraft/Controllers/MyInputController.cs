using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using PaintCraft.Canvas1;
using PaintCraft.Tools;
using UnityEngine;

namespace PaintCraft.Controllers
{
	public abstract class MyInputController : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CMakeSnapshot_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public MyInputController _003C_003E4__this;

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
			public _003CMakeSnapshot_003Ed__26(int _003C_003E1__state)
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

		public static int TouchCount;

		public CanvasController Canvas;

		private Dictionary<int, BrushContext> contextByLineId;

		private Vector2 previousPosition;

		protected bool _automakeSnapshotOnLineEnd;

		private bool IsPatternMode;

		[SerializeField]
		private AudioClip ColorFill;

		private RaycastHit2D hitInfo;

		private bool IsColorFilled;

		private int FilledRegionCount;

		private RenderTexture beginLineTexture;

		private bool lineTerminated;

		private SnapshotCommand snapCommand;

		private bool finalSnapshotInProgress;

		public Dictionary<int, BrushContext> ContextByLineId => null;

		public abstract bool DontAllowInteraction(Vector2 worldPosition);

		public void BeginLine(LineConfig lineConfig, int lineId, Vector2 inputPosition, Vector2 ClickedPos, bool interactionAllowCheck = false, bool isFromCanvas = false)
		{
		}

		public void ContinueLine(int lineId, Vector2 inputPosition, Vector2 ClickedPos, bool checkCoordInRect = true)
		{
		}

		public void EndLine(int lineId, Vector2 inputPosition, Vector2 ClickedPos, bool discardStroke = false)
		{
		}

		private void setPositionofSelectedEraser(LineConfig lineConfig, Vector2 pos)
		{
		}

		public void DisCardStroke()
		{
		}

		private void ShowTapParticle(Vector2 position)
		{
		}

		private GameObject ReturnPatternClickedObject(out RaycastHit2D hit, Vector2 position)
		{
			hit = default(RaycastHit2D);
			return null;
		}

		private void TestInvokeClearCanvas()
		{
		}

		public void StoreStateBeforeSnapshot()
		{
		}

		[IteratorStateMachine(typeof(_003CMakeSnapshot_003Ed__26))]
		public IEnumerator MakeSnapshot()
		{
			return null;
		}
	}
}
