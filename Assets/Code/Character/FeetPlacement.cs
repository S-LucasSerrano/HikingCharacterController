using UnityEngine;

public class FeetPlacement : MonoBehaviour
{
    [Space]
	[SerializeField] Animator animator = null;
	[Space]
	[SerializeField] float detectionUp = 1.5f;
	[SerializeField] float detectionDown = 1.5f;
	[SerializeField] LayerMask groundMask = 255;
	[Space]
	[SerializeField] float feetDamp = 0.07f;
	[SerializeField] float spineDamp = 0.05f;

	[Space]
	[SerializeField] Transform root = null;
	[SerializeField] Transform spine = null;
	[SerializeField] Transform leftFoot = null;
	[SerializeField] Transform rightFoot = null;

	FootData leftFootData = new();
	FootData rightFootData = new();

	float spineDampHeight = 0;
	float spineDampVelocity = 0;


	// ------------------------------------------------------------------------

	private void Start()
	{
		leftFootData.bone = leftFoot;
		rightFootData.bone = rightFoot;

		leftFootData.dampGroundHeight = leftFootData.bone.position.y;
		rightFootData.dampGroundHeight = rightFootData.bone.position.y;
		spineDampHeight = spine.position.y;
	}

	void LateUpdate()
    {
		// Place feet
		PlaceFootOnGround(leftFootData);
		PlaceFootOnGround(rightFootData);

		// Place spine
		Transform lowestFoot = leftFootData.bone;
		if (rightFootData.bone.position.y < lowestFoot.position.y)
			lowestFoot = rightFootData.bone;

		spineDampHeight = Mathf.SmoothDamp(spineDampHeight, lowestFoot.position.y, ref spineDampVelocity, spineDamp);

		var spineHeight = spine.position.y - root.position.y;
		var spinePos = spine.position;
		spinePos.y = spineDampHeight + spineHeight;

		spine.position = spinePos;
	}

	public void PlaceFootOnGround(FootData foot)
	{
		Vector3 rayOrigin = foot.bone.position + Vector3.up * detectionUp;
		RaycastHit hit;
		if (Physics.Raycast(rayOrigin, Vector3.down, out hit, detectionUp + detectionDown, groundMask))
		{
			foot.dampGroundHeight = Mathf.SmoothDamp(foot.dampGroundHeight, hit.point.y, ref foot.dampVelocity, feetDamp);
			var groundPoint = hit.point;
			groundPoint.y = foot.dampGroundHeight;

			var footHeight = foot.bone.position.y - root.position.y;
			var targetPosition = groundPoint + Vector3.up * footHeight;

			foot.bone.position = targetPosition;
		}
	}


	// =========================================================================

	public class FootData
	{
		public Transform bone =	null;
		
		public float dampGroundHeight = 0;
		public float dampVelocity = 0;
	}


	// =========================================================================

	private void OnDrawGizmos()
	{
		if (Application.isPlaying == false)
			return;

		DrawFootGizmo(leftFootData, Color.red);
		DrawFootGizmo(rightFootData, Color.blue);
	}

	private void DrawFootGizmo(FootData foot, Color color)
	{
		Vector3 rayOrigin = foot.bone.position + Vector3.up * detectionUp;
		RaycastHit hit;
		if (Physics.Raycast(rayOrigin, Vector3.down, out hit, detectionUp + detectionDown, groundMask))
		{
			Gizmos.color = color;
			Gizmos.DrawSphere(hit.point, 0.07f);
		}
	}
}
