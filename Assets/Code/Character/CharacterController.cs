using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterController : MonoBehaviour
{
	Rigidbody myRigid =	null;
	InputAction moveInput = null;

    [Space]
	[SerializeField] Transform cameraPivot = null;

	[Space]
	[SerializeField] float walkingSpeed = 10.0f;
	[SerializeField] float maxDegreesDelta = 10.0f;

	[Space]
	[SerializeField] float groundDetectionUp = 1f;
	[SerializeField] float groundDetectionDown = 0.5f;
	[SerializeField] LayerMask groundDetectionMask = 255;

	[Space]
	[SerializeField] Animator animator = null;

	public RaycastHit groundRayHit { get; private set; }


	// -----------------------------------------------------------------------

	private void Start()
	{
		myRigid = GetComponent<Rigidbody>();
		moveInput = InputSystem.actions.FindAction("Move");
	}

	private void FixedUpdate()
	{
		// Place on the ground
		RaycastHit hit;
		if (Physics.Raycast(transform.position + Vector3.up * groundDetectionUp, Vector3.down, out hit, groundDetectionUp + groundDetectionDown, groundDetectionMask))
		{
			transform.position = new Vector3(transform.position.x, hit.point.y, transform.position.z);
			myRigid.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
		}
		else
		{
			myRigid.constraints = RigidbodyConstraints.FreezeRotation;
		}
		groundRayHit = hit;

		// Player Inut
		var input = moveInput.ReadValue<Vector2>();
		if (input.x != 0 || input.y != 0)
		{
			// Look in the input direction based on the camera.
			Vector3 dir = new Vector3();
			dir += cameraPivot.forward * input.y;
			dir += cameraPivot.right * input.x;
			Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);

			transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, maxDegreesDelta);

			// Move forward
			Vector3 forwardDirection = transform.forward;
			transform.position += forwardDirection * walkingSpeed * Time.deltaTime;

			// Animation
			animator.SetBool("walking", true);
		}
		else
		{
			animator.SetBool("walking", false);
		}
	}

	private void OnDrawGizmos()
	{
		RaycastHit hit;
		if (Physics.Raycast(transform.position + Vector3.up * groundDetectionUp, Vector3.down, out hit, groundDetectionUp + groundDetectionDown, groundDetectionMask))
		{
			// Draw the ray origin and its collision point
			Gizmos.color = Color.coral;
			Gizmos.DrawSphere(transform.position + Vector3.up * groundDetectionUp, 0.1f);
			Gizmos.DrawSphere(hit.point, 0.1f);

			// Draw relevant axes.
			Gizmos.color = Color.blue;
			Gizmos.DrawRay(hit.point, transform.forward);

			Gizmos.color = Color.red;
			Gizmos.DrawRay(hit.point, transform.right);

			Gizmos.color = Color.yellow;
			Gizmos.DrawRay(hit.point, hit.normal);

			Gizmos.color = Color.green;
			var forwardDirection = Vector3.Cross(transform.right, hit.normal);
			Gizmos.DrawRay(hit.point, forwardDirection);
		}
	}
}
