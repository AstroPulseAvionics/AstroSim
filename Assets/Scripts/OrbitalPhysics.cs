using UnityEngine;

public class OrbitalPhysics : MonoBehaviour
{
    public Body gravitySource;
    public Body orbitingObject;
    public float gravitationalConstant = 0.1f;
    public float timeStep = 0.01f;
    public float speedFactor = 1.0f;
    [SerializeField] private float orbitRadius;
    [SerializeField] private Vector3 acceleration;

    void Start()
    {
        Time.fixedDeltaTime = timeStep;
    }

    void FixedUpdate()
    {
        // Update fixedDeltaTime in case timeStep was changed in Inspector
        Time.fixedDeltaTime = timeStep;

        // Set speed based on speedFactor
        Time.timeScale = speedFactor;

        // Update velocity
        acceleration = CalculateAcceleration();
        orbitingObject.UpdateVelocity(acceleration * timeStep);

        // Update position
        orbitingObject.UpdatePosition(timeStep);

        // Update orbit radius for debugging
        orbitRadius = (orbitingObject.transform.position - gravitySource.transform.position).magnitude;
    }

    public Vector3 CalculateAcceleration()
    {
        Vector3 forceDirection = (gravitySource.transform.position - orbitingObject.transform.position).normalized;
        float distSqr = (gravitySource.transform.position - orbitingObject.transform.position).sqrMagnitude;
        Vector3 force = gravitySource.mass * orbitingObject.mass * this.gravitationalConstant * forceDirection / distSqr;
        Vector3 acceleration1 = force / orbitingObject.mass;
        return acceleration1;
    }
}
