using NUnit.Framework.Internal.Commands;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Thruster : MonoBehaviour
{
    Body attachedBody;
    Body gravitySource;
    LineRenderer lineRenderer;
    public float thrustPower = 0.1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attachedBody = GetComponent<Body>();
        gravitySource = FindFirstObjectByType<OrbitalPhysics>().gravitySource;
        lineRenderer = lineRenderer = GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow))
        {
            // If UpArrow is pressed, apply thrust counterclockwise, perpendicular to the radius of orbit
            Vector3 thrustDirection = Vector3.Cross((gravitySource.transform.position - attachedBody.transform.position).normalized, Vector3.forward);
            Vector3 thrust = thrustDirection * thrustPower;

            // If DownArrow is pressed, apply thrust backward
            if (Input.GetKey(KeyCode.DownArrow))
            {
                thrust = -thrust;
            }

            // Draw thrust direction
            Vector3[] startEnd = new Vector3[2]{attachedBody.transform.position, attachedBody.transform.position + thrust};
            lineRenderer.SetPositions(startEnd);
            lineRenderer.startColor = Color.red;
            lineRenderer.endColor = Color.red;
            lineRenderer.startWidth = 1;
            lineRenderer.endWidth = 1;

            attachedBody.UpdateVelocity(thrust / attachedBody.mass * Time.deltaTime);
        }
    }
}
