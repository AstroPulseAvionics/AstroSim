using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class SimulationRuntimeUIController : MonoBehaviour
{
    private TMP_InputField runtimeInputField;
    private OrbitalPhysics orbitalPhysics;
    private OrbitPathDisplay[] pathDisplays;
    private Button runSimulationButton;
    private GameObject bodies;
    private float pendingRuntimeSeconds;
    private bool hasInitializedFromRuntime;

    void Awake()
    {
        CacheReferences();
    }

    void Start()
    {
        CacheReferences();
        BindInputField();
        BindRunButton();
        SyncInputFromRuntime();
    }

    void Update()
    {
        if (hasInitializedFromRuntime)
            return;

        CacheReferences();
        SyncInputFromRuntime();
    }

    void OnDestroy()
    {
        if (runtimeInputField != null)
            runtimeInputField.onEndEdit.RemoveListener(OnRuntimeInputEndEdit);
        if (runSimulationButton != null)
            runSimulationButton.onClick.RemoveListener(OnRunSimulationClicked);
    }

    void CacheReferences()
    {
        if (runtimeInputField == null)
        {
            GameObject simRuntimeRow = GameObject.Find("Sim Runtime");
            if (simRuntimeRow != null)
                runtimeInputField = simRuntimeRow.GetComponentInChildren<TMP_InputField>(true);
        }

        if (runSimulationButton == null)
        {
            GameObject runButtonObject = GameObject.Find("RunSimulationButton");
            if (runButtonObject != null)
                runSimulationButton = runButtonObject.GetComponent<Button>();
        }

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
    }

    void BindInputField()
    {
        if (runtimeInputField == null) return;

        runtimeInputField.onEndEdit.RemoveListener(OnRuntimeInputEndEdit);
        runtimeInputField.onEndEdit.AddListener(OnRuntimeInputEndEdit);
    }

    void BindRunButton()
    {
        if (runSimulationButton == null) return;

        runSimulationButton.onClick.RemoveListener(OnRunSimulationClicked);
        runSimulationButton.onClick.AddListener(OnRunSimulationClicked);
    }

    void SyncInputFromRuntime()
    {
        if (runtimeInputField == null || orbitalPhysics == null) return;
        pendingRuntimeSeconds = Mathf.Max(0f, orbitalPhysics.SimulationRuntimeSeconds);
        runtimeInputField.text = pendingRuntimeSeconds.ToString("0.###", CultureInfo.InvariantCulture);
        hasInitializedFromRuntime = true;
    }

    void OnRuntimeInputEndEdit(string input)
    {
        if (!TryParseRuntimeSeconds(input, out float parsedSeconds))
            parsedSeconds = pendingRuntimeSeconds;

        pendingRuntimeSeconds = Mathf.Clamp(parsedSeconds, 0f, OrbitalPhysics.MaxSimulationRuntimeSeconds);
        if (runtimeInputField != null)
            runtimeInputField.text = pendingRuntimeSeconds.ToString("0.###", CultureInfo.InvariantCulture);
    }

    void OnRunSimulationClicked()
    {
        ApplyRuntimeToSimulation(pendingRuntimeSeconds);
    }

    void ApplyRuntimeToSimulation(float runtimeSeconds)
    {
        CacheReferences();
        if (orbitalPhysics == null) return;

        orbitalPhysics.SetSimulationRuntimeSeconds(runtimeSeconds);
        orbitalPhysics.ResetSimulationState();

        if (runtimeInputField != null)
            runtimeInputField.text = runtimeSeconds.ToString("0.###", CultureInfo.InvariantCulture);

        int runtimeStepLimit = Mathf.Max(1, orbitalPhysics.GetTotalRuntimeStepCount());
        if (pathDisplays == null) return;

        foreach (OrbitPathDisplay pathDisplay in pathDisplays)
        {
            if (pathDisplay == null) continue;
            pathDisplay.numSteps = runtimeStepLimit;
            pathDisplay.RecomputePath();
        }
    }

    bool TryParseRuntimeSeconds(string input, out float runtimeSeconds)
    {
        runtimeSeconds = 0f;
        if (string.IsNullOrWhiteSpace(input))
            return false;

        bool parsedInvariant = float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out runtimeSeconds);
        if (!parsedInvariant)
        {
            bool parsedCurrent = float.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out runtimeSeconds);
            if (!parsedCurrent)
                return false;
        }

        runtimeSeconds = Mathf.Max(0f, runtimeSeconds);
        return true;
    }
}
