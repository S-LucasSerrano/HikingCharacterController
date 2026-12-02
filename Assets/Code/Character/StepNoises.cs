using UnityEngine;

public class StepNoises : MonoBehaviour
{
	 [Space]
	 [SerializeField] SoundEffect stepSound = null;
	 [SerializeField] AudioSource audioSource = null;

	// Function called by the animator.
    public void Step()
	{
		stepSound.Play(audioSource);
	}
}
