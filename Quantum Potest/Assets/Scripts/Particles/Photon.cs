using UnityEngine;

[RequireComponent (typeof(Rigidbody))]
public class Photon : MonoBehaviour {
	[SerializeField] int energy;
	[SerializeField] float radius;
	[SerializeField] LayerMask collidesWith;

	//Rigidbody _rb;

	Vector3 _dir;

	Capturer[] _capturers;

	private void OnEnable() {
		//_rb = GetComponent<Rigidbody>();

		_capturers = FindObjectsByType<Capturer>();
		_dir = transform.forward;

		TickManager.instance.Subscribe(this);
	}

	private void OnDestroy() {
		TickManager.instance.Unsubscribe(this);
	}

	//private void Update() {
	//	_rb.linearVelocity = GameManager.instance.SpeedOfLight * transform.forward;
	//}

	//private void OnCollisionEnter(Collision collision) {
	//	if (collision.collider.TryGetComponent(out Excitable other)) {
	//		other.Excite(energy);
	//	}

	//	if (collision.collider.TryGetComponent(out Reflective wall)) {
	//		Reflect(collision.contacts[0]);

	//		return;
	//	}

	//	Destroy(gameObject);
	//}

	//void Reflect(ContactPoint point) {
	//	Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 1);

	//	Vector3 normal = point.normal;

	//	transform.forward -= 2 * Vector3.Dot(normal, transform.forward) * normal;

	//	if (hit.collider != null) {
	//		transform.position = hit.point + transform.forward * transform.localScale.magnitude / Mathf.Sqrt(3);
	//	}
	//}

	public void Move(float dt) {
		Vector3 origin = transform.position;

		Vector3 delta = dt * GameManager.instance.SpeedOfLight * _dir;

		Vector3 target = origin + delta;

		bool didHit = Physics.SphereCast(origin, radius, _dir, out RaycastHit hit, delta.magnitude, collidesWith); 

		if (didHit) {
			transform.position = hit.point;

			if (hit.collider.TryGetComponent(out Reflective _)) {
				float dis = Vector3.Distance(origin, hit.point);

				_dir = Vector3.Reflect(-_dir, hit.normal);

				Move(dis / delta.magnitude * dt);
				return;
			}

			if (hit.collider.TryGetComponent(out Excitable particle)) {
				particle.Excite(energy);
			}

			Destroy(gameObject);
			return;
		}

		transform.position = target;
	}
}
