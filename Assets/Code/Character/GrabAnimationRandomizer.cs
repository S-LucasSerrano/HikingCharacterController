using System.Collections;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class GrabAnimationRandomizer : MonoBehaviour
{
    [Space]
	[SerializeField] Animator animator = null;
	[SerializeField] CharacterController charController = null;

	[Space]
	[SerializeField] Vector2 randomAnimChange = new(5, 20);

	[Space]
	[SerializeField] float angleToSteep = 55;
	[SerializeField] float minSteepTime = 3;

	Coroutine currentRoutine = null;


	// ----------------------------------------------------------------------

	void Start()
	{
		currentRoutine = StartCoroutine(RandomAnimationLoop());
	}

	bool wasSteep = false;
	float steepTime = 0;

	void Update()
	{
		bool isSteep = false;

		var floorDir = Vector3.Cross(transform.right, charController.groundRayHit.normal);
		var floorAngle = Vector3.Angle(Vector3.up, floorDir);
		if (floorAngle <= 55)
			isSteep = true;

		// The frame we get on steep ground...
		if (isSteep == true && wasSteep == false)
		{
			StopCoroutine(currentRoutine);
			Grab(true, true);
		}
		// The frame we return to flat ground...
		if (isSteep == false && wasSteep == true)
		{
			currentRoutine = StartCoroutine(TransitionToFlat());
		}

		// Count how much time we've been on steep ground
		if (isSteep)
			steepTime += Time.deltaTime;
		else
			steepTime = 0;

		wasSteep = isSteep;
	}


	// ----------------------------------------------------------------------

	IEnumerator TransitionToFlat()
	{
		yield return new WaitForSeconds(minSteepTime - steepTime);
		Grab(false, true);
		yield return RandomAnimationLoop();
	}

	IEnumerator RandomAnimationLoop()
	{
		while (true)
		{
			float randomTime = Random.Range(randomAnimChange.x, randomAnimChange.y);
			yield return new WaitForSeconds(randomTime);

			int randomAnimation = Random.Range(0, 3);
			switch (randomAnimation)
			{
				case 0:
					Grab(false, false);
					break;

				case 1:
					Grab(false, true);
					break;

				case 2:
					Grab(true, true);
					break;
			}
		}
	}

	private void Grab(bool left, bool right)
	{
		animator.SetBool("grab_L", left);
		animator.SetBool("grab_R", right);
	}
}
