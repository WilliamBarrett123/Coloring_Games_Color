using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NativeShareController : MonoBehaviour
{
	public enum nativeSharePlace
	{
		settingScreen = 0,
		quickFacts = 1,
		ourMission = 2,
		whyItsFree = 3,
		addEditUser = 4,
		kidsEducation = 5,
		ourStoryShare = 6,
		other = 7
	}

	[CompilerGenerated]
	private sealed class _003CShareWithImage_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string filePath;

		public NativeShareController _003C_003E4__this;

		public bool IsArtGalleryImageShare;

		private string _003CTitle_003E5__2;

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
		public _003CShareWithImage_003Ed__28(int _003C_003E1__state)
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

	public static NativeShareController Instance;

	private string selectedSharingOption;

	private string FBShareText;

	private string WhatsappShareText;

	private string TwitterShareText;

	private string GmailShareText_1;

	private string GmailShareText_2;

	private string GmailShareText_3;

	private string GeneralShareText;

	private string FBMessengerShareText;

	private string gameLink;

	private string Message;

	private string Subject;

	private string buildIdentifier;

	[HideInInspector]
	public string nativeShareButtonName;

	[SerializeField]
	private Texture2D our_StoreImageText;

	[SerializeField]
	private TextAsset our_StoreImageWebPFile;

	[HideInInspector]
	public Sprite imageShareSprite;

	private string shareSpritename;

	private Texture2D shareImage;

	private string CapturedImage_Path;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private bool CheckForAppInstalled(string bundleID)
	{
		return false;
	}

	private bool isInternetAvailable()
	{
		return false;
	}

	public void onNativeShare(string ApplicationName, nativeSharePlace screenName = nativeSharePlace.other, string filePath = "", bool IsfromArtGallery = false)
	{
	}

	private void onAndroidShare(string ApplicationName, string filePath = "", bool IsfromArtGallery = false)
	{
	}

	public void onNativeShareWithImage(string filePath = "", bool IsArtGalleryImageShare = false)
	{
	}

	[IteratorStateMachine(typeof(_003CShareWithImage_003Ed__28))]
	private IEnumerator ShareWithImage(string filePath = "", bool IsArtGalleryImageShare = false)
	{
		return null;
	}

	private string StoreImageAndReturnFilePath(string fileName = "")
	{
		return null;
	}

	private string TestResizeImage(string fileName)
	{
		return null;
	}

	private void clearShareImage()
	{
	}

	public static Texture2D LoadImageFromFilePath(string filePath)
	{
		return null;
	}

	public void PrintButtonClicked(string orientation, string screenType, string filePath = "")
	{
	}

	private void clearPrintImage()
	{
	}

	private Texture2D ScaleTexture(Texture2D source, int targetWidth, int targetHeight)
	{
		return null;
	}
}
