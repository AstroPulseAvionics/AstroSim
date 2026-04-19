using System.Globalization;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class SimulationResultsUIController : MonoBehaviour
{
    private const float ThrusterPowerConsumptionWatts = 450f;

    private OrbitalPhysics orbitalPhysics;
    private OrbitPathDisplay[] orbitPathDisplays;
    private TMP_InputField minAltitudeInput;
    private TMP_InputField maxAltitudeInput;
    private TMP_Text orbitStabilityValueText;
    private TMP_Text timeToDeorbitValueText;
    private TMP_Text powerRequiredValueText;
    private Thruster thruster;
    private GameObject bodies;

    void Awake()
    {
        CacheReferences();
    }

    void LateUpdate()
    {
        UpdateOrbitStabilityResult();
        UpdateTimeToDeorbitResult();
        UpdatePowerRequiredResult();
    }

    void CacheReferences()
    {
        if (orbitalPhysics == null)
        {
            if (bodies == null)
                bodies = GameObject.Find("Bodies");

            if (bodies != null)
            {
                orbitalPhysics = bodies.GetComponent<OrbitalPhysics>();
                orbitPathDisplays = bodies.GetComponentsInChildren<OrbitPathDisplay>(true);
            }
        }
        else if ((orbitPathDisplays == null || orbitPathDisplays.Length == 0) && bodies != null)
        {
            orbitPathDisplays = bodies.GetComponentsInChildren<OrbitPathDisplay>(true);
        }

        if (thruster == null && orbitalPhysics != null && orbitalPhysics.satellite != null)
            thruster = orbitalPhysics.satellite.thruster;

        if (minAltitudeInput == null || maxAltitudeInput == null)
        {
            GameObject altitudeValuesObject = GameObject.Find("Altitude Values");
            if (altitudeValuesObject != null)
            {
                Transform minRow = altitudeValuesObject.transform.Find("Min");
                Transform maxRow = altitudeValuesObject.transform.Find("Max");

                if (minRow != null)
                    minAltitudeInput = minRow.GetComponentInChildren<TMP_InputField>(true);
                if (maxRow != null)
                    maxAltitudeInput = maxRow.GetComponentInChildren<TMP_InputField>(true);
            }
        }

        if (orbitStabilityValueText == null)
        {
            GameObject simulationResultsObject = GameObject.Find("Simulation Results");
            if (simulationResultsObject != null)
            {
                Transform stabilityValue = simulationResultsObject.transform.Find("Contents/Orbit Stability/Value");
                if (stabilityValue != null)
                    orbitStabilityValueText = stabilityValue.GetComponent<TMP_Text>();

                Transform timeToDeorbitValue = simulationResultsObject.transform.Find("Contents/Time To Deorbit/Value");
                if (timeToDeorbitValue != null)
                    timeToDeorbitValueText = timeToDeorbitValue.GetComponent<TMP_Text>();

                Transform powerRequiredValue = simulationResultsObject.transform.Find("Contents/Power Required/Value");
                if (powerRequiredValue != null)
                    powerRequiredValueText = powerRequiredValue.GetComponent<TMP_Text>();
            }
        }
    }

    void UpdateOrbitStabilityResult()
    {
        CacheReferences();
        if (orbitStabilityValueText == null || orbitalPhysics == null)
            return;

        if (!TryParseAltitudeKm(minAltitudeInput, out float minAltitudeKm) ||
            !TryParseAltitudeKm(maxAltitudeInput, out float maxAltitudeKm))
        {
            orbitStabilityValueText.text = "N/A";
            return;
        }

        if (minAltitudeKm > maxAltitudeKm)
        {
            float temp = minAltitudeKm;
            minAltitudeKm = maxAltitudeKm;
            maxAltitudeKm = temp;
        }

        if (!TryGetPredictedAltitudeBoundsKm(out float predictedMinAltitudeKm, out float predictedMaxAltitudeKm))
        {
            orbitStabilityValueText.text = "N/A";
            return;
        }

        bool stable = predictedMinAltitudeKm >= minAltitudeKm && predictedMaxAltitudeKm <= maxAltitudeKm;
        orbitStabilityValueText.text = stable ? "Stable" : "Unstable";
    }

    bool TryGetPredictedAltitudeBoundsKm(out float minAltitudeKm, out float maxAltitudeKm)
    {
        minAltitudeKm = 0f;
        maxAltitudeKm = 0f;

        if (orbitPathDisplays == null || orbitPathDisplays.Length == 0)
            return false;

        bool found = false;
        float minAltitude_m = float.PositiveInfinity;
        float maxAltitude_m = float.NegativeInfinity;

        foreach (OrbitPathDisplay pathDisplay in orbitPathDisplays)
        {
            if (pathDisplay == null || pathDisplay.orbitalPhysics == null || pathDisplay.virtualBody == null)
                continue;

            minAltitude_m = Mathf.Min(minAltitude_m, pathDisplay.PredictedMinAltitude_m);
            maxAltitude_m = Mathf.Max(maxAltitude_m, pathDisplay.PredictedMaxAltitude_m);
            found = true;
        }

        if (!found)
            return false;

        minAltitudeKm = minAltitude_m / 1000f;
        maxAltitudeKm = maxAltitude_m / 1000f;
        return true;
    }

    bool TryParseAltitudeKm(TMP_InputField inputField, out float altitudeKm)
    {
        altitudeKm = 0f;
        if (inputField == null || string.IsNullOrWhiteSpace(inputField.text))
            return false;

        bool parsedInvariant = float.TryParse(inputField.text, NumberStyles.Float, CultureInfo.InvariantCulture, out altitudeKm);
        if (!parsedInvariant)
        {
            bool parsedCurrent = float.TryParse(inputField.text, NumberStyles.Float, CultureInfo.CurrentCulture, out altitudeKm);
            if (!parsedCurrent)
                return false;
        }

        return true;
    }

    void UpdateTimeToDeorbitResult()
    {
        CacheReferences();
        if (timeToDeorbitValueText == null || orbitalPhysics == null)
            return;

        if (!TryGetPredictedTimeToDeorbitSeconds(out float predictedTimeToDeorbitFromNow))
        {
            timeToDeorbitValueText.text = "N/A";
            return;
        }

        timeToDeorbitValueText.text = FormatDuration(predictedTimeToDeorbitFromNow);
    }

    bool TryGetPredictedTimeToDeorbitSeconds(out float predictedTimeSeconds)
    {
        predictedTimeSeconds = 0f;

        if (orbitPathDisplays == null || orbitPathDisplays.Length == 0)
            return false;

        bool found = false;
        float minTime = float.PositiveInfinity;

        foreach (OrbitPathDisplay pathDisplay in orbitPathDisplays)
        {
            if (pathDisplay == null || !pathDisplay.PredictedWillCollide)
                continue;

            minTime = Mathf.Min(minTime, pathDisplay.PredictedTimeToCollisionSeconds);
            found = true;
        }

        if (!found || float.IsNaN(minTime) || float.IsInfinity(minTime))
            return false;

        predictedTimeSeconds = Mathf.Max(0f, minTime);
        return true;
    }

    string FormatDuration(float totalSeconds)
    {
        float safeSeconds = Mathf.Max(0f, totalSeconds);
        int hours = Mathf.FloorToInt(safeSeconds / 3600f);
        int minutes = Mathf.FloorToInt((safeSeconds % 3600f) / 60f);
        float seconds = safeSeconds % 60f;

        if (hours > 0)
            return $"{hours}h {minutes}m {seconds:00.0}s";
        if (minutes > 0)
            return $"{minutes}m {seconds:00.0}s";

        return $"{seconds:F1} s";
    }

    void UpdatePowerRequiredResult()
    {
        CacheReferences();
        if (powerRequiredValueText == null || thruster == null)
            return;

        float configuredThrust_N = Mathf.Max(0f, thruster.thrustPower_N);
        if (configuredThrust_N <= 0f)
        {
            powerRequiredValueText.text = FormatPowerWatts(0f);
            return;
        }

        // If either pulse parameter is zero, periodic thrust is effectively disabled.
        if (thruster.thrustPeriod_s <= 0f || thruster.thrustDuration_s <= 0f)
        {
            powerRequiredValueText.text = FormatPowerWatts(0f);
            return;
        }

        float dutyCycle = 1f;
        bool validPeriodicSettings =
            thruster.periodicThrustEnabled &&
            thruster.thrustPeriod_s > 0f &&
            thruster.thrustDuration_s > 0f;

        if (validPeriodicSettings)
            dutyCycle = Mathf.Clamp01(thruster.thrustDuration_s / thruster.thrustPeriod_s);

        float averagePowerRequired_W = ThrusterPowerConsumptionWatts * dutyCycle;
        powerRequiredValueText.text = FormatPowerWatts(averagePowerRequired_W);
    }

    string FormatPowerWatts(float watts)
    {
        float safePower = Mathf.Max(0f, watts);
        return $"{safePower:F1} W";
    }
}
