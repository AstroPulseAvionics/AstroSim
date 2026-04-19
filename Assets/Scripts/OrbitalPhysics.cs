using UnityEngine;

public class OrbitalPhysics : MonoBehaviour
{
    public const float MaxSimulationRuntimeSeconds = 864000000f;

    public Earth earth;
    public Satellite satellite;
    public float gravitationalConstant = 6.67430e-11f;
    public float timeStep = 0.01f;
    public float speedFactor = 1.0f;
    [SerializeField] private float simulationRuntimeSeconds = 86400f;
    [SerializeField] private float simulatedElapsedTimeSeconds = 0f;
    public float currentAltitude_m;
    [SerializeField] private float observedMinAltitude_m;
    [SerializeField] private float observedMaxAltitude_m;
    [SerializeField] private float currentOrbitRadius_m;
    public Vector3 currentGravitationalAcceleration;
    public Vector3 currentDragAcceleration;
    public Vector3 currentThrustAcceleration;
    public Vector3 currentTotalAcceleration;
    [SerializeField] private GameObject collisionMarker;
    [SerializeField] private bool hasSatelliteCollided;
    [HideInInspector] public static bool newThrust = false;

    void Start()
    {
        Time.fixedDeltaTime = timeStep;
        if (collisionMarker == null)
            collisionMarker = GameObject.Find("Collision Marker");

        currentOrbitRadius_m = (satellite.position - earth.transform.position).magnitude;
        currentAltitude_m = currentOrbitRadius_m - earth.radius_m;
        observedMinAltitude_m = currentAltitude_m;
        observedMaxAltitude_m = currentAltitude_m;
        hasSatelliteCollided = currentAltitude_m <= 0f;
        if (hasSatelliteCollided)
            HandleCollision();
    }

    void OnValidate()
    {
        // Update fixedDeltaTime in case timeStep was changed in Inspector
        Time.fixedDeltaTime = Mathf.Max(0.0001f, timeStep);
    }

    void FixedUpdate()
    {
        if (HasReachedRuntimeLimit())
        {
            if (satellite != null)
            {
                satellite.currentThrust_N = 0f;
                currentThrustAcceleration = Vector3.zero;
            }
            return;
        }

        // Update orbit radius
        currentOrbitRadius_m = (satellite.position - earth.transform.position).magnitude;

        // Halt simulation if satellite collides with Earth
        currentAltitude_m = currentOrbitRadius_m - earth.radius_m;
        observedMinAltitude_m = Mathf.Min(observedMinAltitude_m, currentAltitude_m);
        observedMaxAltitude_m = Mathf.Max(observedMaxAltitude_m, currentAltitude_m);
        if (currentAltitude_m <= 0)
        {
            HandleCollision();
            return;
        }

        // Update velocity
        currentTotalAcceleration = CalculateAcceleration();
        satellite.UpdateVelocity(currentTotalAcceleration * timeStep);

        // Update position
        satellite.UpdatePosition(timeStep);
        currentOrbitRadius_m = (satellite.position - earth.transform.position).magnitude;
        currentAltitude_m = currentOrbitRadius_m - earth.radius_m;
        if (currentAltitude_m <= 0f)
        {
            HandleCollision();
            return;
        }

        simulatedElapsedTimeSeconds = Mathf.Min(simulationRuntimeSeconds, simulatedElapsedTimeSeconds + timeStep);
    }

    public float SimulationRuntimeSeconds => simulationRuntimeSeconds;
    public float SimulatedElapsedTimeSeconds => simulatedElapsedTimeSeconds;
    public float ObservedMinAltitude_m => observedMinAltitude_m;
    public float ObservedMaxAltitude_m => observedMaxAltitude_m;
    public bool HasSatelliteCollided => hasSatelliteCollided;

    public void SetSimulationRuntimeSeconds(float seconds)
    {
        simulationRuntimeSeconds = Mathf.Clamp(seconds, 0f, MaxSimulationRuntimeSeconds);
    }

    public int GetTotalRuntimeStepCount()
    {
        if (timeStep <= 0f)
            return 0;

        return Mathf.CeilToInt(simulationRuntimeSeconds / timeStep);
    }

    public int GetRemainingSimulationSteps()
    {
        if (timeStep <= 0f)
            return 0;

        float remainingSeconds = Mathf.Max(0f, simulationRuntimeSeconds - simulatedElapsedTimeSeconds);
        return Mathf.CeilToInt(remainingSeconds / timeStep);
    }

    public bool HasReachedRuntimeLimit()
    {
        float tolerance = Mathf.Max(0.0001f, Mathf.Abs(timeStep) * 0.5f);
        return simulatedElapsedTimeSeconds >= (simulationRuntimeSeconds - tolerance);
    }

    public void ResetSimulationState()
    {
        if (satellite == null || earth == null)
            return;

        simulatedElapsedTimeSeconds = 0f;
        satellite.currentVelocity_mps = satellite.initialVelocity_mps;
        satellite.position = satellite.initialPosition;
        satellite.transform.position = satellite.GetTransform();
        satellite.transform.rotation = satellite.initialRotation;
        satellite.currentThrust_N = 0f;
        currentThrustAcceleration = Vector3.zero;
        if (satellite.thruster != null)
        {
            LineRenderer thrusterLine = satellite.thruster.GetComponent<LineRenderer>();
            if (thrusterLine != null)
            {
                thrusterLine.startWidth = 0f;
                thrusterLine.endWidth = 0f;
            }
        }

        currentOrbitRadius_m = (satellite.position - earth.transform.position).magnitude;
        currentAltitude_m = currentOrbitRadius_m - earth.radius_m;
        observedMinAltitude_m = currentAltitude_m;
        observedMaxAltitude_m = currentAltitude_m;
        currentTotalAcceleration = CalculateAcceleration();
        hasSatelliteCollided = false;
        if (collisionMarker == null)
            collisionMarker = GameObject.Find("Collision Marker");
        if (collisionMarker != null)
            collisionMarker.transform.position = Vector3.zero;

        // Force path systems to regenerate from the reset state.
        newThrust = true;
    }

    void HandleCollision()
    {
        hasSatelliteCollided = true;

        Vector3 radial = satellite.position - earth.transform.position;
        if (radial.sqrMagnitude <= 1e-6f)
            radial = satellite.transform.position - earth.transform.position;
        if (radial.sqrMagnitude <= 1e-6f)
            radial = Vector3.right;

        satellite.position = earth.transform.position + radial.normalized * earth.radius_m;
        satellite.transform.position = satellite.GetTransform();
        satellite.currentVelocity_mps = Vector3.zero;
        satellite.currentThrust_N = 0f;
        currentThrustAcceleration = Vector3.zero;
        currentOrbitRadius_m = earth.radius_m;
        currentAltitude_m = 0f;

        if (collisionMarker == null)
            collisionMarker = GameObject.Find("Collision Marker");
        if (collisionMarker != null)
            collisionMarker.transform.position = satellite.transform.position;
    }

    public Vector3 CalculateAcceleration(Satellite satelliteBody = null, float simulationTimeSeconds = -1f)
    {
        if (satelliteBody == null) satelliteBody = satellite;

        Vector3 gravitationalAcceleration;
        Vector3 dragAcceleration = Vector3.zero;
        Vector3 thrustAcceleration = Vector3.zero;

        Vector3 toEarth = earth.transform.position - satelliteBody.position;
        float distSqr = toEarth.sqrMagnitude;
        if (distSqr <= 1e-6f)
        {
            gravitationalAcceleration = Vector3.zero;
        }
        else
        {
            Vector3 forceDirection = toEarth.normalized;
            Vector3 force = earth.mass_kg * satelliteBody.mass_kg * this.gravitationalConstant * forceDirection / distSqr;
            gravitationalAcceleration = force / satelliteBody.mass_kg;
            if (!IsFiniteVector(gravitationalAcceleration))
                gravitationalAcceleration = Vector3.zero;
        }

        if (earth.hasAtmosphere && earth.atmosphere != null)
        {
            float alt_m = (satelliteBody.position - earth.transform.position).magnitude - earth.radius_m;
            dragAcceleration = earth.atmosphere.CalculateDragAcceleration(
                                                    satelliteBody.currentVelocity_mps,
                                                    alt_m,
                                                    satelliteBody.surfaceArea_m2,
                                                    satelliteBody.mass_kg);
            if (!IsFiniteVector(dragAcceleration))
                dragAcceleration = Vector3.zero;
        }

        float resolvedSimulationTime = simulationTimeSeconds >= 0f ? simulationTimeSeconds : simulatedElapsedTimeSeconds;
        thrustAcceleration = CalculateThrustAcceleration(satelliteBody, resolvedSimulationTime);

        if (satelliteBody == satellite)
        {
            currentGravitationalAcceleration = gravitationalAcceleration;
            currentDragAcceleration = dragAcceleration;
            currentThrustAcceleration = thrustAcceleration;
        }

        return gravitationalAcceleration + dragAcceleration + thrustAcceleration;
    }

    Vector3 CalculateThrustAcceleration(Satellite satelliteBody, float simulationTimeSeconds)
    {
        if (satellite == null || satellite.thruster == null || satelliteBody == null || satelliteBody.mass_kg <= 0f)
        {
            if (satelliteBody == satellite && satellite != null)
                satellite.currentThrust_N = 0f;
            return Vector3.zero;
        }

        Thruster thruster = satellite.thruster;
        bool applyManualThrust = satellite.thrustEnabled && thruster.thrustPower_N > 0f;
        bool applyPeriodicThrust = !applyManualThrust && thruster.IsPeriodicThrustActiveAtTime(simulationTimeSeconds);
        if (!applyManualThrust && !applyPeriodicThrust)
        {
            if (satelliteBody == satellite)
            {
                satellite.currentThrust_N = 0f;
                currentThrustAcceleration = Vector3.zero;
            }
            return Vector3.zero;
        }

        if (satelliteBody == satellite)
        {
            satellite.currentThrust_N = Mathf.Max(0f, thruster.thrustPower_N);
        }

        return thruster.GetThrustAcceleration(satelliteBody.position, satelliteBody.mass_kg);
    }

    static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

    static bool IsFiniteVector(Vector3 value)
    {
        return IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z);
    }
}
