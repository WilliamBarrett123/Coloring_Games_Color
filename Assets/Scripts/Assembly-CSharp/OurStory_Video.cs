using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Video;

public class OurStory_Video : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CPlayVideoAfterClicked_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool IsCallFrameDelay;

		public OurStory_Video _003C_003E4__this;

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
		public _003CPlayVideoAfterClicked_003Ed__31(int _003C_003E1__state)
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

	public static OurStory_Video Instance;

	[SerializeField]
	private VideoPlayer thisVideoplayer;

	[SerializeField]
	public GameObject btn_Play;

	[SerializeField]
	public GameObject btn_Pause;

	[SerializeField]
	public GameObject btn_Download;

	[SerializeField]
	public GameObject btn_Replay;

	[SerializeField]
	public GameObject btn_Motivations;

	[SerializeField]
	public GameObject btn_AllScreen;

	[SerializeField]
	public GameObject btn_share;

	private bool isPlayingVideo;

	private bool isGamePause;

	public bool isFromInitialHelp;

	[HideInInspector]
	public bool isFromOurStory;

	private double videoProgressTime;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 size)
	{
	}

	private void OnDisable()
	{
	}

	private void selectSelectableAfterDelay()
	{
	}

	private void OnVideoDownloadCompletedEvent(bool isresult)
	{
	}

	private void AssetDownloadProgress(AssetInfo _AssetInfo)
	{
	}

	private void OnVideoPlayFinished(VideoPlayer player)
	{
	}

	private void OnVideoPrepareCompleted(VideoPlayer player)
	{
	}

	public void onCloseButtonPressed(GameObject thisGameObject)
	{
	}

	private void CallSettingScreen()
	{
	}

	private void DisplayMessage()
	{
	}

	public void onReplayButtonPressed(GameObject thisGameObject)
	{
	}

	private void setKeybaordHighlight()
	{
	}

	public void onPlayButtonPressed(GameObject thisGameObject)
	{
	}

	public void onPauseButtonPressed(GameObject thisGameObject)
	{
	}

	[IteratorStateMachine(typeof(_003CPlayVideoAfterClicked_003Ed__31))]
	private IEnumerator PlayVideoAfterClicked(bool IsCallFrameDelay = false)
	{
		return null;
	}

	private void StopBGMusicAfterDelay()
	{
	}

	public void onClickAnyPlace(GameObject thisGameObject)
	{
	}

	private void DisablePauseButton()
	{
	}

	public void onShareButtonClicked(GameObject thisGameObject)
	{
	}

	private void onNativeButtonPress()
	{
	}
}
