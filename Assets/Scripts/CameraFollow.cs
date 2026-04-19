using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset;

    void LateUpdate()
    {
        if (target == null) return;

        // Desired camera position
        Vector3 desiredPosition = target.position + offset;

        // Follow
        transform.position = desiredPosition;

        // In 2D keep z fixed (camera must look down on XY plane)
        transform.position = new Vector3(transform.position.x, transform.position.y, -10f);
    }
}