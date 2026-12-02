using UnityEngine;

[CreateAssetMenu(fileName = "SoundEffect", menuName = "Scriptable Objects/SoundEffect")]
public class SoundEffect : ScriptableObject
{
	[Space]
	[SerializeField] AudioClip[] soundClips = { };
	[SerializeField] Vector2 pitchRange = new(.9f, 1.2f);


	public AudioClip GetRandomClip()
	{
		int randomIndex = Random.Range(0, soundClips.Length);
		return soundClips[randomIndex];
	}

	public float GetRandomPitch()
	{
		return Random.Range(pitchRange.x, pitchRange.y);
	}

	public void Play(AudioSource source)
	{
		var clip = GetRandomClip();
		var pitch = GetRandomPitch();

		source.Stop();
		source.clip = clip;
		source.pitch = pitch;
		source.Play();
	}
}
