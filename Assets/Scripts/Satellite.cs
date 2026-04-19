using UnityEngine;

public class Satellite : MonoBehaviour
{
    public Thruster thruster;
    public float mass_kg;
    public float surfaceArea_m2;
    public Vector3 initialVelocity_mps;
    public Vector3 currentVelocity_mps;
    public Vector3 initialPosition;
    public Vector3 position;
    [HideInInspector] public Quaternion initialRotation;
    public float orbitRadiusScaleFactor;
    public float orbitRadiusShiftValue;
    public bool thrustEnabled = false;
    public float currentThrust_N;

    void Awake()
    {
        initialRotation = transform.rotation;
        currentVelocity_mps = initialVelocity_mps;
        position = initialPosition;
        transform.position = GetTransform();
    }

    void OnValidate()
    {
        var orbitDisplay = GetComponentInParent<OrbitPathDisplay>();
        if (orbitDisplay != null)
            orbitDisplay.RecomputePath();
    }

    public Vector3 GetTransform()
    {
        if (!IsFiniteVector(position))
            return transform.position;

        float magnitude = position.magnitude;
        if (!IsFinite(magnitude))
            return transform.position;

        Vector3 direction = magnitude > 1e-6f ? position / magnitude : Vector3.right;
        float shiftedMagnitude = (magnitude * orbitRadiusScaleFactor) - orbitRadiusShiftValue;
        if (!IsFinite(shiftedMagnitude))
            return transform.position;

        return direction * shiftedMagnitude;
    }

    public void UpdateVelocity(Vector3 velocityChange_mps)
    {
        if (!IsFiniteVector(velocityChange_mps))
            return;

        currentVelocity_mps += velocityChange_mps;
        if (!IsFiniteVector(currentVelocity_mps))
            currentVelocity_mps = Vector3.zero;
    }

    public void UpdatePosition(float currentTimeStep)
    {
        if (!IsFinite(currentTimeStep))
            return;
        if (!IsFiniteVector(currentVelocity_mps))
            currentVelocity_mps = Vector3.zero;

        position += currentTimeStep * currentVelocity_mps;
        if (!IsFiniteVector(position))
            return;

        Vector3 transformPosition = GetTransform();
        if (IsFiniteVector(transformPosition))
            transform.position = transformPosition;

        if (currentVelocity_mps.sqrMagnitude > 1e-12f && IsFiniteVector(currentVelocity_mps))
        {
            float roll = Mathf.Atan2(currentVelocity_mps.x, currentVelocity_mps.y) * Mathf.Rad2Deg;
            if (!IsFinite(roll))
                return;

            // Preserve current X and Y rotations
            Vector3 currentEuler = transform.rotation.eulerAngles;
            if (!IsFiniteVector(currentEuler))
                currentEuler = Vector3.zero;

            float targetZ = -(roll + 90f);
            if (!IsFinite(targetZ))
                return;

            transform.rotation = Quaternion.Euler(currentEuler.x, currentEuler.y, targetZ);
        }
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
