using UnityEngine;

public class Body : MonoBehaviour
{
    public float mass;
    public Vector3 initialVelocity;
    public Vector3 currentVelocity;

    void Start()
    {
        currentVelocity = initialVelocity;
    }

    public void UpdateVelocity(Vector3 velocityChange)
    {
        currentVelocity += velocityChange;
    }

    public void UpdatePosition(float currentTimeStep)
    {
        transform.position += currentVelocity * currentTimeStep;
    }
}
