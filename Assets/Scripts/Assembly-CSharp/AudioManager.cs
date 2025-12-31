using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CPlayClip_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AudioClip CurrentClip;

		public AudioManager _003C_003E4__this;

		public float Delay;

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

	public static AudioManager Instance;

	private bool MusicStatus;

	private bool SoundStatus;

	[SerializeField]
	private AudioClip buttonClickSound;

	[SerializeField]
	private AudioClip SwapSound;

	private AudioSource audioSource;

	public bool isMusicEnabled => false;

	public bool isSoundEnabled => false;

	public event Action<bool> OnMusicStatusChangedEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action<bool> OnSoundStatusChangedEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	public void initAudioStatus()
	{
	}

	public void initPlayAudioFirstTime()
	{
	}

	public void ToggleMusicStatus(bool state)
	{
	}

	public void ToggleSoundStatus(bool state)
	{
	}

	public void SetMusicStatus(bool Status)
	{
	}

	public void SetSoundStatus(bool Status)
	{
	}

	public void PlayButtonClickSound(bool IsSwap = false)
	{
	}

	public void PlayClickSoundForced()
	{
	}

	public void PlayColorFillSound(AudioClip Clip)
	{
	}

	public void StopBackgroundMusicinOurStory()
	{
	}

	public void StartBackgroundMusicinOurStory()
	{
	}

	[IteratorStateMachine(typeof(_003CPlayClip_003Ed__28))]
	public IEnumerator PlayClip(AudioClip CurrentClip, float Delay = 0f)
	{
		return null;
	}

	public bool IsNewLocalizationLanguage()
	{
		return false;
	}
}
