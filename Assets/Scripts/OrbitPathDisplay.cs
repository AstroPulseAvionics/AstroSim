using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(LineRenderer))]
public class OrbitPathDisplay : MonoBehaviour
{
    public OrbitalPhysics orbitalPhysics;
    public int numSteps = 1000;

    LineRenderer lr;

    void Awake()
    {
        AssignLR();
    }
    void AssignLR()
    {
        lr = GetComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.widthMultiplier = 0.5f;
        lr.startColor = lr.endColor = Color.white;

        // Put orbit line in its own sorting layer/order
        lr.sortingLayerName = "Default";
        lr.sortingOrder = -1; // behind the satellite sprite
    }

    void Update()
    {
        var virtualBody = new VirtualBody(orbitalPhysics.orbitingObject);
        var drawPoints = new Vector3[numSteps];

        // Simulate
        for (int step = 0; step < numSteps; step++)
        {
            // Update velocity
            virtualBody.velocity += CalculateAcceleration(virtualBody) * orbitalPhysics.timeStep;
            // Update position
            Vector3 newPos = virtualBody.position + virtualBody.velocity * orbitalPhysics.timeStep;
            virtualBody.position = newPos;
            drawPoints[step] = newPos;
        }

        // Draw
        if (lr == null)
            AssignLR();
        lr.positionCount = drawPoints.Length;
        lr.SetPositions(drawPoints);
    }

    class VirtualBody
    {
        public Vector3 position;
        public Vector3 velocity;
        public float mass;

        public VirtualBody(Body body)
        {
            position = body.transform.position;
            if (Application.isPlaying)
                velocity = body.currentVelocity;
            else
                velocity = body.initialVelocity;
            mass = body.mass;
        }
    }
    
    Vector3 CalculateAcceleration(VirtualBody virtualBody)
    {
        Vector3 forceDirection = (orbitalPhysics.gravitySource.transform.position - virtualBody.position).normalized;
        float distSqr = (orbitalPhysics.gravitySource.transform.position - virtualBody.position).sqrMagnitude;
        Vector3 force = orbitalPhysics.gravitySource.mass * virtualBody.mass * orbitalPhysics.gravitationalConstant * forceDirection / distSqr;
        Vector3 acceleration = force / virtualBody.mass;
        return acceleration;
    }
}