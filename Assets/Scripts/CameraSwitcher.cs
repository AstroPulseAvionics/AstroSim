using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public Camera earthCamera;
    public Camera satelliteCamera;
    private bool isEarthView = true;

    void Start()
    {
        // Start with Earth camera active
        earthCamera.enabled = true;
        satelliteCamera.enabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // press Space to switch
        {
            isEarthView = !isEarthView;

            if (isEarthView)
                Debug.Log("Switched to Earth View");
            else
                Debug.Log("Switched to Satellite View");

            earthCamera.enabled = isEarthView;
            satelliteCamera.enabled = !isEarthView;
        }
    }
}