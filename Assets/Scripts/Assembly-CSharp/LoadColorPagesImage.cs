using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class LoadColorPagesImage : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CLoadimageFromPath_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<ImageData> DataList;

		public LoadColorPagesImage _003C_003E4__this;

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
		public _003CLoadimageFromPath_003Ed__2(int _003C_003E1__state)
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

	public string DirName;

	private byte[] _byte;

	private void OnBecameVisible()
	{
	}

	[IteratorStateMachine(typeof(_003CLoadimageFromPath_003Ed__2))]
	private IEnumerator LoadimageFromPath(List<ImageData> DataList)
	{
		return null;
	}

	private Texture2D LoadSpriteFromResources()
	{
		return null;
	}

	private Texture2D IsImgExistInPersistantPath()
	{
		return null;
	}
}
