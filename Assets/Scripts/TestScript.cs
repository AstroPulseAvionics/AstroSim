using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(LineRenderer))]
public class TestScript : MonoBehaviour
{
    LineRenderer lineRenderer;
    public float vectorLength = 30f;
    public float vectorWidth = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startColor = Color.red;
        lineRenderer.endColor = Color.red;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
    }

    // Update is called once per frame
    void Update()
    {
        // If UpArrow is pressed, apply thrust counterclockwise, perpendicular to the radius of orbit
        Vector3 thrustDirection = Vector3.up;

        // Draw thrust direction as an arrow
        Vector3 start = transform.position;
        Vector3 end = start + vectorLength * thrustDirection;

        // Main arrow shaft and arrowhead
        float arrowHeadLength = vectorLength * 0.2f;
        float arrowHeadAngle = 45f;
        // Vector3 straightRight = Quaternion.Euler(0, 0, -90) * thrustDirection;
        // Vector3 straightLeft = Quaternion.Euler(0, 0, 90) * thrustDirection;
        Vector3 right = Quaternion.Euler(0, 0, arrowHeadAngle) * -thrustDirection;
        Vector3 left = Quaternion.Euler(0, 0, -arrowHeadAngle) * -thrustDirection;
        // Vector3 arrowStraightRight = end + straightRight.normalized * 0.1f;
        Vector3 arrowRight = end + right.normalized * arrowHeadLength;
        // Vector3 arrowStraightLeft = end + straightLeft.normalized * 0.1f;
        Vector3 arrowLeft = end + left.normalized * arrowHeadLength;

        // Draw arrow shaft and arrowhead as a continuous line
        lineRenderer.positionCount = 12;
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        lineRenderer.SetPosition(2, end);
        lineRenderer.SetPosition(3, arrowLeft);
        lineRenderer.SetPosition(4, arrowLeft);
        lineRenderer.SetPosition(5, end);
        lineRenderer.SetPosition(6, end);
        lineRenderer.SetPosition(7, arrowRight);
        lineRenderer.SetPosition(8, arrowRight);
        lineRenderer.SetPosition(9, end);
        lineRenderer.SetPosition(10, end);
        lineRenderer.SetPosition(11, start);
        lineRenderer.startWidth = vectorWidth;
        lineRenderer.endWidth = vectorWidth;
    }
}
