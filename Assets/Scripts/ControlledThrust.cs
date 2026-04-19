using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(Satellite))]
public class ControlledThrust : MonoBehaviour
{
    Satellite satellite;
    Earth earth;
    OrbitalPhysics physics;
    public float thrustPower_N = 0.02215f;
    public float targetAltitude_m = 200000f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        satellite = GetComponent<Satellite>();
        physics = FindFirstObjectByType<OrbitalPhysics>();
        earth = physics.earth;
    }

    void FixedUpdate()
    {
        float speedToMatchAlt = math.sqrt((satellite.position - earth.transform.position).magnitude * physics.currentGravitationalAcceleration.magnitude);

        // 0 = too slow, 1 = just right, 2 = too fast
        int speedBand = 0;
        if (satellite.currentVelocity_mps.magnitude > speedToMatchAlt)
            speedBand = 2;
        else if (satellite.currentVelocity_mps.magnitude < speedToMatchAlt)
            speedBand = 0;
        else
            speedBand = 1;

        if (speedBand == 0 && physics.currentAltitude_m < targetAltitude_m)
        {
            Vector3 thrustDirection = Vector3.Cross((earth.transform.position - satellite.transform.position).normalized, Vector3.forward);
            Vector3 thrust = thrustDirection * thrustPower_N;
            satellite.currentThrust_N = thrust.magnitude;
            satellite.UpdateVelocity(thrust / satellite.mass_kg * Time.deltaTime);
        }
    }
}
