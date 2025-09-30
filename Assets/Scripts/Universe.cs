using UnityEngine;

public class Universe : MonoBehaviour
{
    public Body[] bodies;
    public static float timeStep = 0.01f;
    public static float gravitationalConstant = 0.1f;

    void FixedUpdate()
    {
        foreach (Body body in bodies)
        {
            body.UpdateVelocity(bodies);
        }

        foreach (Body body in bodies)
        {
            body.UpdatePosition();
        }
    }
}