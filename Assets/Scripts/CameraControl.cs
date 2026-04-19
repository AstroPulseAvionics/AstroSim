using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Camera))]
public class CameraControl : MonoBehaviour
{
    public bool iso;

    [Header("Target Settings")]
    public Transform target;              // Object to orbit around
    public float startDistance = 10f;          // Starting distance
    public float distance;
    public float minDistance = 2f;
    public float maxDistance = 50f;

    [Header("Orbit Controls")]
    public float rotationSpeed = 120f;    // Mouse orbit speed
    public float zoomSpeed = 10f;         // Scroll wheel sensitivity
    public float smoothing = 10f;         // Camera smoothing
    public float unscaledTimeMultiplier = 100f; // Match old feel at x100 while ignoring game time scale

    [Header("Vertical Angle Limits")]
    public float minY = -20f;
    public float maxY = 80f;

    private float yaw;
    private float pitch;
    private Camera cam;

    private void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("OrbitCamera has no target assigned.");
            enabled = false;
            return;
        }

        // Initialize rotation based on current camera orientation
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
        distance = startDistance;
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (!target) return;
        bool pointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        float dt = Time.unscaledDeltaTime * unscaledTimeMultiplier;

        // Mouse right button drag to orbit
        if (Input.GetMouseButton(0) && !pointerOverUI)
        {
            yaw += Input.GetAxis("Mouse X") * rotationSpeed * dt;
            pitch -= Input.GetAxis("Mouse Y") * rotationSpeed * dt;

            pitch = Mathf.Clamp(pitch, minY, maxY);
        }

        // Scroll wheel to zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f && !iso && !pointerOverUI)
        {
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        } else if (scroll != 0f && !pointerOverUI)
        {
            cam.orthographicSize -= scroll * zoomSpeed;
        }

        // Convert spherical to world coords
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
        Vector3 desiredPos = target.position - rot * Vector3.forward * distance;

        // Smooth movement
        transform.position = Vector3.Lerp(transform.position, desiredPos, dt * smoothing);
        transform.rotation = Quaternion.Lerp(transform.rotation, rot, dt * smoothing);
    }

    public void RecenterToTarget()
    {
        if (!target) return;

        // Match yaw/pitch to camera orientation
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;

        // Recompute distance
        distance = startDistance;
    }

    public void SyncFrom(CameraControl source)
    {
        if (source == null) return;

        target = source.target;
        startDistance = source.startDistance;
        distance = source.distance;
        minDistance = source.minDistance;
        maxDistance = source.maxDistance;
        minY = source.minY;
        maxY = source.maxY;
        yaw = source.yaw;
        pitch = source.pitch;

        transform.position = source.transform.position;
        transform.rotation = source.transform.rotation;

        if (cam == null) cam = GetComponent<Camera>();
        Camera sourceCam = source.GetComponent<Camera>();
        if (cam != null && sourceCam != null && cam.orthographic && sourceCam.orthographic)
            cam.orthographicSize = sourceCam.orthographicSize;
    }
}
