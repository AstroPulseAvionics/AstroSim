using UnityEngine;

public class Body : MonoBehaviour
{
    public float mass;
    public Vector3 initialVelocity;
    Vector3 currentVelocity;

    void Start()
    {
        currentVelocity = initialVelocity;
    }

    public void UpdateVelocity(Body[] allBodies)
    {
        foreach (Body otherBody in allBodies)
        {
            if (otherBody != this)
            {
                float distSqr = (otherBody.transform.position - this.transform.position).sqrMagnitude;
                Vector3 forceDirection = (otherBody.transform.position - this.transform.position).normalized;
                Vector3 force = otherBody.mass * this.mass * Universe.gravitationalConstant * forceDirection / distSqr;
                Vector3 acceleration = force / this.mass;
                currentVelocity += acceleration * Universe.timeStep;
            }
        }
    }

    public void UpdatePosition()
    {
        transform.position += currentVelocity * Universe.timeStep;
    }
}
