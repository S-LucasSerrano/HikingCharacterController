using UnityEngine;

public class CameraCollision : MonoBehaviour
{
	[Space]
	[SerializeField] Transform camera = null;
	[SerializeField] LayerMask collisionMask = 255;
	[SerializeField] float minDistance = 1.0f;
	[Space]
	[SerializeField][Range(0, 1)] float lerp = 0.2f;

	Vector3 originalPos = Vector3.zero;


	// -------------------------------------------------------------------------

	private void Awake()
	{
		originalPos = camera.localPosition;
	}

	void Update()
	{
		Vector3 camPos = camera.parent.TransformPoint(originalPos);
		Vector3 camCenter = camera.parent.TransformPoint(Vector3.zero);

		Vector3 targetPos = camera.position;

		RaycastHit hit;
		if (Physics.Linecast(camCenter, camPos, out hit, collisionMask))
		{
			float distance = Mathf.Clamp(hit.distance - 0.1f, minDistance, originalPos.magnitude);
			targetPos = originalPos.normalized * distance;
		}
		else
		{
			targetPos = originalPos;
		}
		camera.localPosition = Vector3.Lerp(camera.localPosition, targetPos, lerp);
	}

	
	// -------------------------------------------------------------------------

	private void OnDrawGizmosSelected()
	{
		if (Application.isPlaying == false)
			return;

		Vector3 camPos = camera.parent.TransformPoint(originalPos);
		Vector3 camCenter = camera.parent.TransformPoint(Vector3.zero);

		Gizmos.color = Color.red;
		Gizmos.DrawSphere(camCenter, 0.3f);

		Gizmos.color = Color.purple;
		Gizmos.DrawLine(camCenter, camPos);

		Gizmos.color = Color.blue;
		Gizmos.DrawSphere(camPos, 0.3f);
	}
}
