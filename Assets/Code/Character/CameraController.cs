using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
	InputAction lookInput = null;

	[Space]
	[SerializeField] Transform horPivot = null;
	[SerializeField] Transform verPivot = null;
	[Space]
	[SerializeField] float gamepadSensitivity = 1.0f;
	[SerializeField] float mouseSensitivity = 1.0f;
	[Space]
	[SerializeField] float topLimit = 85f;
	[SerializeField] float bottomLimit = 85f;


	// -----------------------------------------------------------------------

	private void Start()
	{
		lookInput = InputSystem.actions.FindAction("Look");
	}


	// -----------------------------------------------------------------------

	void Update()
    {
		HorizontalInput();
		VerticalInput();
	}

	private void HorizontalInput()
	{
		float input = 0;

		if (Gamepad.current != null)
		{
			input = Gamepad.current.rightStick.x.value;
			horPivot.Rotate(Vector3.up, input * gamepadSensitivity * Time.deltaTime, Space.Self);
		}

		input = Mouse.current.delta.x.value;
		horPivot.Rotate(Vector3.up, input * mouseSensitivity * Time.deltaTime, Space.Self);
	}

	private void VerticalInput()
	{
		float input = 0;

		if (Gamepad.current != null)
		{
			input = Gamepad.current.rightStick.y.value;
			verPivot.Rotate(Vector3.left, input * gamepadSensitivity * Time.deltaTime, Space.Self);
		}

		input = Mouse.current.delta.y.value;
		verPivot.Rotate(Vector3.left, input * mouseSensitivity * Time.deltaTime, Space.Self);

		var angle = verPivot.localRotation.eulerAngles.x;
		if (angle > 0 && angle < 180 && angle > topLimit)
		{
			var rot = new Vector3(topLimit, 0, 0);
			verPivot.localRotation = Quaternion.Euler(rot);
		}
		if (angle < 360 && angle > 180 && angle < 360 - bottomLimit)
		{
			var rot = new Vector3(360 - bottomLimit,0,0);
			verPivot.localRotation = Quaternion.Euler(rot);
		}
	}
}
