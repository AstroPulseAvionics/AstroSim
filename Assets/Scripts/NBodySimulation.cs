using UnityEngine;

public class NBodySimulation : MonoBehaviour
{
    public float timeStep = 0.01f;
    Body[] bodies;
    void Awake()
    {
        bodies = FindObjectsByType<Body>(FindObjectsSortMode.None);
        Time.fixedDeltaTime = timeStep;
    }
    void FixedUpdate()
    {
        for (int i = 0; i < bodies.Length; i++)
        {
            bodies[i].UpdateVelocity(bodies);
        }
        for (int i = 0; i < bodies.Length; i++)
        {
            bodies[i].UpdatePosition();
        }
    }
}