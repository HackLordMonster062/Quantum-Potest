using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour {
	[Header("Values")]
	[SerializeField] float walkSpeed;
	[SerializeField] float sensitivity;
	[SerializeField] float lowBound;
	[SerializeField] float highBound;

	[Header("Physics")]
	[SerializeField] float mass;

	PlayerControls _controls;
	Rigidbody _rb;

	// Runtime
	Vector3 _direction;

	Transform _cameraRef;

	float _xRotation, _yRotation;

	private void Awake() {
		_controls = new();
		_rb = GetComponent<Rigidbody>();
		_cameraRef = Camera.main.transform;

		_xRotation = Vector3.Angle(Vector3.forward, transform.forward);
	}

	void FixedUpdate() {
		Vector2 input = _controls.Movement.Move.ReadValue<Vector2>();

		_direction = transform.forward * input.y + transform.right * input.x;
		_direction = Vector3.ClampMagnitude(_direction, 1);

		_rb.linearVelocity = (_direction * walkSpeed).Modify(y: _rb.linearVelocity.y);
	}

	void LateUpdate() {
		Vector2 look = _controls.Movement.Look.ReadValue<Vector2>() * sensitivity;

		_xRotation += look.x;
		_yRotation = Mathf.Clamp(_yRotation - look.y, lowBound, highBound);

		transform.rotation = Quaternion.Euler(0f, _xRotation, 0);
		_cameraRef.localRotation = Quaternion.Euler(_yRotation, 0, 0);
	}

	private void OnEnable() {
		_controls.Enable();
	}

	private void OnDisable() {
		_controls.Disable();
	}

	private void OnDestroy() {
		_controls.Dispose();
	}
}