using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(Satellite))]
public class Thruster : MonoBehaviour
{
    Satellite satellite;
    Earth earth;
    OrbitalPhysics orbitalPhysics;
    LineRenderer lineRenderer;
    public float thrustPower_N = 0.02215f;
    public float vectorLength = 30f;
    public float vectorWidth = 2f;
    public bool periodicThrustEnabled = false;
    public float thrustPeriod_s = 600f; // Time between automatic thrusts
    public float thrustDuration_s = 0f; // Pulse duration each period

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnsureReferences();
        if (lineRenderer == null)
            return;
        lineRenderer.enabled = false;
        lineRenderer.startColor = Color.red;
        lineRenderer.endColor = Color.red;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
    }

    void OnValidate()
    {
        var orbitDisplay = GetComponentInParent<OrbitPathDisplay>();
        if (orbitDisplay != null)
            orbitDisplay.RecomputePath();       
    }

    void FixedUpdate()
    {
        if (!EnsureReferences())
            return;
        lineRenderer.enabled = false;
    }

    public bool IsPeriodicThrustActiveAtTime(float simulationTimeSeconds)
    {
        if (!periodicThrustEnabled || thrustPower_N <= 0f || thrustPeriod_s <= 0f || thrustDuration_s <= 0f)
            return false;

        float period = Mathf.Max(0.0001f, thrustPeriod_s);
        float activeDuration = Mathf.Min(thrustDuration_s, period);
        float cycleTime = Mathf.Repeat(Mathf.Max(0f, simulationTimeSeconds), period);
        return cycleTime < activeDuration;
    }

    public Vector3 GetThrustDirection(Vector3 bodyPosition)
    {
        if (!EnsureReferences())
            return Vector3.right;

        Vector3 radialToEarth = (earth.transform.position - bodyPosition).normalized;
        Vector3 thrustDirection = Vector3.Cross(radialToEarth, Vector3.forward);
        if (thrustDirection.sqrMagnitude <= 1e-8f)
            return Vector3.right;

        return thrustDirection.normalized;
    }

    public Vector3 GetThrustVector(Vector3 bodyPosition)
    {
        return GetThrustDirection(bodyPosition) * Mathf.Max(0f, thrustPower_N);
    }

    public Vector3 GetThrustAcceleration(Vector3 bodyPosition, float massKg)
    {
        if (massKg <= 0f)
            return Vector3.zero;

        return GetThrustVector(bodyPosition) / massKg;
    }

    bool EnsureReferences()
    {
        if (satellite == null)
            satellite = GetComponent<Satellite>();
        if (orbitalPhysics == null)
            orbitalPhysics = FindFirstObjectByType<OrbitalPhysics>();
        if (earth == null && orbitalPhysics != null)
            earth = orbitalPhysics.earth;
        if (lineRenderer == null)
            lineRenderer = GetComponent<LineRenderer>();

        return satellite != null && earth != null && lineRenderer != null;
    }

    void ClearThrust()
    {
        satellite.currentThrust_N = 0f;
        lineRenderer.enabled = false;
    }
}
