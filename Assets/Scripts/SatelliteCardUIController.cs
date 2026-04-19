using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class SatelliteCardUIController : MonoBehaviour
{
    private TMP_InputField massInputField;
    private TMP_InputField surfaceAreaInputField;
    private TMP_InputField initialAltitudeInputField;
    private TMP_InputField initialSpeedInputField;
    private Button runSimulationButton;
    private OrbitalPhysics orbitalPhysics;
    private OrbitPathDisplay[] pathDisplays;
    private GameObject bodies;
    private bool hasInitializedInputs;

    void Awake()
    {
        CacheReferences();
    }

    void Start()
    {
        CacheReferences();
        BindRunButton();
        PopulateInputsFromSimulation();
    }

    void Update()
    {
        if (hasInitializedInputs)
            return;

        CacheReferences();
        PopulateInputsFromSimulation();
    }

    void OnDestroy()
    {
        if (runSimulationButton != null)
            runSimulationButton.onClick.RemoveListener(OnRunSimulationClicked);
    }

    void CacheReferences()
    {
        if (orbitalPhysics == null || pathDisplays == null || pathDisplays.Length == 0)
        {
            if (bodies == null)
                bodies = GameObject.Find("Bodies");

            if (bodies != null)
            {
                if (orbitalPhysics == null)
                    orbitalPhysics = bodies.GetComponent<OrbitalPhysics>();
                pathDisplays = bodies.GetComponentsInChildren<OrbitPathDisplay>(true);
            }
        }

        if (runSimulationButton == null)
        {
            GameObject runButtonObject = GameObject.Find("RunSimulationButton");
            if (runButtonObject != null)
                runSimulationButton = runButtonObject.GetComponent<Button>();
        }

        if (massInputField != null &&
            surfaceAreaInputField != null &&
            initialAltitudeInputField != null &&
            initialSpeedInputField != null)
            return;

        GameObject rightPanel = GameObject.Find("RightPanel");
        if (rightPanel == null) return;

        Transform satelliteCardContents = rightPanel.transform.Find("Contents/Satellite/Contents");
        if (satelliteCardContents == null) return;

        if (massInputField == null)
            massInputField = FindInputField(satelliteCardContents, "Mass");
        if (surfaceAreaInputField == null)
            surfaceAreaInputField = FindInputField(satelliteCardContents, "Surface Area");
        if (initialAltitudeInputField == null)
            initialAltitudeInputField = FindInputField(satelliteCardContents, "Initial Altitude");
        if (initialSpeedInputField == null)
            initialSpeedInputField = FindInputField(satelliteCardContents, "Initial Speed");
    }

    TMP_InputField FindInputField(Transform parent, string rowName)
    {
        Transform row = parent.Find(rowName);
        if (row == null) return null;

        Transform input = row.Find("InputField (TMP)");
        if (input == null) return null;

        return input.GetComponent<TMP_InputField>();
    }

    void BindRunButton()
    {
        if (runSimulationButton == null) return;

        runSimulationButton.onClick.RemoveListener(OnRunSimulationClicked);
        runSimulationButton.onClick.AddListener(OnRunSimulationClicked);
    }

    void PopulateInputsFromSimulation()
    {
        if (orbitalPhysics == null || orbitalPhysics.satellite == null || orbitalPhysics.earth == null)
            return;

        Satellite satellite = orbitalPhysics.satellite;
        Earth earth = orbitalPhysics.earth;

        float altitudeKm = ((satellite.initialPosition - earth.transform.position).magnitude - earth.radius_m) / 1000f;
        float speedMps = satellite.initialVelocity_mps.magnitude;

        if (massInputField != null)
            massInputField.text = satellite.mass_kg.ToString("0.###", CultureInfo.InvariantCulture);
        if (surfaceAreaInputField != null)
            surfaceAreaInputField.text = satellite.surfaceArea_m2.ToString("0.###", CultureInfo.InvariantCulture);
        if (initialAltitudeInputField != null)
            initialAltitudeInputField.text = Mathf.Max(0f, altitudeKm).ToString("0.###", CultureInfo.InvariantCulture);
        if (initialSpeedInputField != null)
            initialSpeedInputField.text = Mathf.Max(0f, speedMps).ToString("0.###", CultureInfo.InvariantCulture);

        hasInitializedInputs =
            massInputField != null &&
            surfaceAreaInputField != null &&
            initialAltitudeInputField != null &&
            initialSpeedInputField != null;
    }

    void OnRunSimulationClicked()
    {
        CacheReferences();
        if (orbitalPhysics == null || orbitalPhysics.satellite == null || orbitalPhysics.earth == null)
            return;

        Satellite satellite = orbitalPhysics.satellite;
        Earth earth = orbitalPhysics.earth;

        float currentAltitudeKm = ((satellite.initialPosition - earth.transform.position).magnitude - earth.radius_m) / 1000f;
        float massKg = ParseOrDefault(massInputField, satellite.mass_kg);
        float surfaceAreaM2 = ParseOrDefault(surfaceAreaInputField, satellite.surfaceArea_m2);
        float altitudeKm = ParseOrDefault(initialAltitudeInputField, currentAltitudeKm);
        float speedMps = ParseOrDefault(initialSpeedInputField, satellite.initialVelocity_mps.magnitude);

        satellite.mass_kg = Mathf.Max(0.0001f, massKg);
        satellite.surfaceArea_m2 = Mathf.Max(0f, surfaceAreaM2);

        Vector3 radialDirection = GetRadialDirection(satellite, earth);
        float targetOrbitRadius = earth.radius_m + Mathf.Max(0f, altitudeKm) * 1000f;
        satellite.initialPosition = earth.transform.position + radialDirection * targetOrbitRadius;

        Vector3 velocityDirection = satellite.initialVelocity_mps;
        if (velocityDirection.sqrMagnitude <= 0.000001f)
        {
            velocityDirection = Vector3.Cross((earth.transform.position - satellite.initialPosition).normalized, Vector3.forward);
            if (velocityDirection.sqrMagnitude <= 0.000001f)
                velocityDirection = Vector3.right;
        }

        satellite.initialVelocity_mps = velocityDirection.normalized * Mathf.Max(0f, speedMps);

        orbitalPhysics.ResetSimulationState();

        if (pathDisplays == null) return;
        foreach (OrbitPathDisplay pathDisplay in pathDisplays)
        {
            if (pathDisplay == null) continue;
            pathDisplay.RecomputePath();
        }
    }

    Vector3 GetRadialDirection(Satellite satellite, Earth earth)
    {
        Vector3 radial = satellite.initialPosition - earth.transform.position;
        if (radial.sqrMagnitude <= 0.000001f)
            radial = satellite.position - earth.transform.position;
        if (radial.sqrMagnitude <= 0.000001f)
            radial = Vector3.right;

        return radial.normalized;
    }

    float ParseOrDefault(TMP_InputField inputField, float defaultValue)
    {
        if (inputField == null || string.IsNullOrWhiteSpace(inputField.text))
            return defaultValue;

        if (float.TryParse(inputField.text, NumberStyles.Float, CultureInfo.InvariantCulture, out float invariantValue))
            return invariantValue;

        if (float.TryParse(inputField.text, NumberStyles.Float, CultureInfo.CurrentCulture, out float currentValue))
            return currentValue;

        return defaultValue;
    }
}
