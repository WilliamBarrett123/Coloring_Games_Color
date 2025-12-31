using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using PaintCraft.Controllers;
using UnityEngine;

public class SaveStickerOnPostRenderer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CGetWhitePixelData_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SaveStickerOnPostRenderer _003C_003E4__this;

		public bool IsWaterWow;

		public List<ImageData> DataList;

		public bool IsOtherMode;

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
		public _003CGetWhitePixelData_003Ed__12(int _003C_003E1__state)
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
	private sealed class _003CStart_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SaveStickerOnPostRenderer _003C_003E4__this;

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
		public _003CStart_003Ed__4(int _003C_003E1__state)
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

	private RenderTexture targetTexture;

	private Texture2D Texture_targetTexture;

	public string SaveFilePath;

	public CanvasController CanvsCon;

	private Color[] colorArray;

	private Color32[,] colors2Darray;

	private Color col;

	private Color col1;

	private bool DoSaveImage;

	[IteratorStateMachine(typeof(_003CStart_003Ed__4))]
	private IEnumerator Start()
	{
		return null;
	}

	private void OnPostRender()
	{
	}

	public static T[,] GetColor2DimArray<T>(T[] oneDimArray, int width, int height)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetWhitePixelData_003Ed__12))]
	public IEnumerator GetWhitePixelData(List<ImageData> DataList, bool IsOtherMode = false, bool IsWaterWow = false)
	{
		return null;
	}

	private void DeleteImageFromSaveFilePath(bool IsWaterWow)
	{
	}

	private void DeleteImageFrompath()
	{
	}

	private void clearRenderTexture()
	{
	}
}
