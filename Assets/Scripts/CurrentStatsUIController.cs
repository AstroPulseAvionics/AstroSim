using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class CurrentStatsUIController : MonoBehaviour
{
    private TMP_Text timeValueText;
    private TMP_Text altitudeValueText;
    private TMP_Text gravityValueText;
    private TMP_Text dragValueText;
    private TMP_Text thrusterValueText;
    private TMP_Text speedValueText;

    private OrbitalPhysics orbitalPhysics;
    private GameObject bodies;

    void Awake()
    {
        CacheReferences();
    }

    void LateUpdate()
    {
        UpdateStatsValues();
    }

    void CacheReferences()
    {
        if (orbitalPhysics == null)
        {
            if (bodies == null)
                bodies = GameObject.Find("Bodies");

            if (bodies != null)
                orbitalPhysics = bodies.GetComponent<OrbitalPhysics>();
        }

        if (altitudeValueText == null || speedValueText == null)
        {
            GameObject currentStats = GameObject.Find("Current Stats");
            if (currentStats == null) return;

            Transform statsRoot = currentStats.transform;
            timeValueText = FindStatsValueText(statsRoot, "Time Elapsed");
            altitudeValueText = FindStatsValueText(statsRoot, "Altitude");
            gravityValueText = FindStatsValueText(statsRoot, "Gravity");
            dragValueText = FindStatsValueText(statsRoot, "Drag");
            thrusterValueText = FindStatsValueText(statsRoot, "Thruster");
            speedValueText = FindStatsValueText(statsRoot, "Speed");
        }
    }

    TMP_Text FindStatsValueText(Transform statsRoot, string rowName)
    {
        Transform row = statsRoot.Find(rowName);
        if (row == null) return null;

        Transform value = row.Find("Value");
        if (value == null) return null;

        return value.GetComponent<TMP_Text>();
    }

    void UpdateStatsValues()
    {
        CacheReferences();
        if (orbitalPhysics == null || orbitalPhysics.satellite == null) return;

        float altitudeKm = orbitalPhysics.currentAltitude_m / 1000f;
        float gravityAccel = orbitalPhysics.currentGravitationalAcceleration.magnitude;
        float dragAccel = orbitalPhysics.currentDragAcceleration.magnitude;
        float thrustAccel = orbitalPhysics.currentThrustAcceleration.magnitude;
        float speed = orbitalPhysics.satellite.currentVelocity_mps.magnitude;
        float elapsedSeconds = orbitalPhysics.SimulatedElapsedTimeSeconds;

        if (timeValueText != null) timeValueText.text = FormatDuration(elapsedSeconds);
        if (altitudeValueText != null) altitudeValueText.text = $"{altitudeKm:F1} km";
        if (gravityValueText != null) gravityValueText.text = $"{gravityAccel:F2} m/s^2";
        if (dragValueText != null) dragValueText.text = $"{dragAccel:F4} m/s^2";
        if (thrusterValueText != null) thrusterValueText.text = $"{thrustAccel:F4} m/s^2";
        if (speedValueText != null) speedValueText.text = $"{speed:F1} m/s";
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
}
