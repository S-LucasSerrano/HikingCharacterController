using UnityEngine;

public class CameraFollowing : MonoBehaviour
{
    [Space]
	[SerializeField] Transform target =	null;
	[SerializeField][Range(0,1)] float lerp = 0.1f;


	private void Update()
	{
		transform.position = Vector3.Lerp(transform.position, target.position, lerp);
	}
}
