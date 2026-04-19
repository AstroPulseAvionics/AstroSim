using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public Camera primaryCamera;
    public GameObject bodies;

    // Legacy camera references kept for existing scene serialization.
    public Camera primaryISO;
    public Camera secondaryCamera;

    private CameraControl primaryOrbit;
    private CameraControl primaryISOOrbit;
    private CameraControl secondaryOrbit;
    private LineRenderer[] pathLineRenderers;
    private SpriteRenderer collisionMarkerRenderer;

    private bool usingPrimary = true;
    public bool iso = true;

    void Awake()
    {
        primaryOrbit = primaryCamera.GetComponent<CameraControl>();
        primaryISOOrbit = primaryISO.GetComponent<CameraControl>();
        secondaryOrbit = secondaryCamera.GetComponent<CameraControl>();

        CachePathLineRenderers();
        EnsureUiControllers();
    }

    void Start()
    {
        SetActiveCamera(true);
    }

    void LateUpdate()
    {
        if (!usingPrimary) return;

        if (iso)
            primaryOrbit.SyncFrom(primaryISOOrbit);
        else
            primaryISOOrbit.SyncFrom(primaryOrbit);
    }

    public void ToggleView()
    {
        usingPrimary = !usingPrimary;
        SetActiveCamera(usingPrimary);
    }

    public void SetIsometricView(bool isEnabled)
    {
        iso = isEnabled;
        // If the user enables isometric mode from UI, force the Earth camera on.
        if (isEnabled)
        {
            usingPrimary = true;
            SetActiveCamera(true);
            return;
        }

        SetActiveCamera(usingPrimary);
    }

    public void SetPathPrediction(bool isEnabled)
    {
        if (pathLineRenderers == null || pathLineRenderers.Length == 0)
            CachePathLineRenderers();
        if (collisionMarkerRenderer == null)
            CacheCollisionMarkerRenderer();

        if (pathLineRenderers != null)
        {
            foreach (LineRenderer line in pathLineRenderers)
            {
                if (line == null)
                    continue;

                // Thruster line renderer is not part of path prediction visuals.
                if (line.GetComponent<Thruster>() != null)
                {
                    line.enabled = false;
                    continue;
                }

                line.enabled = isEnabled;
            }
        }

        if (collisionMarkerRenderer != null)
            collisionMarkerRenderer.enabled = isEnabled;
    }

    void CachePathLineRenderers()
    {
        if (bodies == null)
            bodies = GameObject.Find("Bodies");

        if (bodies == null)
        {
            pathLineRenderers = null;
            return;
        }

        pathLineRenderers = bodies.GetComponentsInChildren<LineRenderer>(true);
    }

    void CacheCollisionMarkerRenderer()
    {
        GameObject collisionMarker = GameObject.Find("Collision Marker");
        if (collisionMarker != null)
            collisionMarkerRenderer = collisionMarker.GetComponent<SpriteRenderer>();
    }

    void EnsureUiControllers()
    {
        if (GetComponent<SpeedUIController>() == null)
            gameObject.AddComponent<SpeedUIController>();

        if (GetComponent<CurrentStatsUIController>() == null)
            gameObject.AddComponent<CurrentStatsUIController>();

        if (GetComponent<SimulationRuntimeUIController>() == null)
            gameObject.AddComponent<SimulationRuntimeUIController>();

        if (GetComponent<SatelliteCardUIController>() == null)
            gameObject.AddComponent<SatelliteCardUIController>();

        if (GetComponent<ThrusterCardUIController>() == null)
            gameObject.AddComponent<ThrusterCardUIController>();

        if (GetComponent<SimulationResultsUIController>() == null)
            gameObject.AddComponent<SimulationResultsUIController>();
    }

    void SetActiveCamera(bool usePrimary)
    {
        if (usePrimary)
        {
            if (iso)
                primaryISOOrbit.SyncFrom(primaryOrbit);
            else
                primaryOrbit.SyncFrom(primaryISOOrbit);
        }

        primaryCamera.enabled = usePrimary && !iso;
        primaryISO.enabled = usePrimary && iso;
        secondaryCamera.enabled = !usePrimary;

        primaryOrbit.enabled = usePrimary && !iso;
        primaryISOOrbit.enabled = usePrimary && iso;
        secondaryOrbit.enabled = !usePrimary;

        if (!usePrimary)
            secondaryOrbit.RecenterToTarget();
    }
}
