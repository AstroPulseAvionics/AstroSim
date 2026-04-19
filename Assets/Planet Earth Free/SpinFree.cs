using UnityEngine;
using System.Collections;
using System.Numerics;
using Vector3 = UnityEngine.Vector3;

/// <summary>
/// Spin the object at a specified speed
/// </summary>
public class SpinFree : MonoBehaviour {
	[Tooltip("Spin: Yes or No")]
	public bool spin;
	[Tooltip("Spin the parent object instead of the object this script is attached to")]
	public bool spinParent;
	// Spin one full revolution every day
	public float speed = 1/240f;
	public int axis = 0;
	private Vector3 vector;

	[HideInInspector]
	public bool clockwise = true;
	[HideInInspector]
	public float direction = 1f;
	[HideInInspector]
	public float directionChangeSpeed = 2f;

    void Start()
    {
		if (axis == 0)
			vector = Vector3.up;
		else if (axis == 1)
			vector = Vector3.right;
		else if (axis == 2)
			vector = Vector3.forward;
    }

    // Update is called once per frame
    void Update() {
		if (direction < 1f) {
			direction += Time.deltaTime / (directionChangeSpeed / 2);
		}

		if (spin) {
			if (clockwise) {
				if (spinParent)
					transform.parent.transform.Rotate(vector, (speed * direction) * Time.deltaTime);
				else
					transform.Rotate(vector, (speed * direction) * Time.deltaTime);
			} else {
				if (spinParent)
					transform.parent.transform.Rotate(-vector, (speed * direction) * Time.deltaTime);
				else
					transform.Rotate(-vector, (speed * direction) * Time.deltaTime);
			}
		}
	}
}