using UnityEngine;

public class DinoToySoundControl : MonoBehaviour
{
	[SerializeField]
	private AudioClip DinoSound1;

	[SerializeField]
	private AudioClip DinoSound2;

	[SerializeField]
	private AudioSource _DinoAudioSource;

	private bool alternatevalue;

	public void PlayDinoStepSound()
	{
	}

	private void PlayClip(AudioClip CurrentClip)
	{
	}
}
