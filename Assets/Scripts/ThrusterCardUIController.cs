using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class ThrusterCardUIController : MonoBehaviour
{
    private const float MillinewtonsPerNewton = 1000f;

    private TMP_InputField thrustPowerInputField;
    private TMP_InputField pulsePeriodInputField;
    private TMP_InputField pulseDurationInputField;
    private TMP_Text thrustPowerLabelText;
    private Toggle periodicThrustToggle;
    private Button runSimulationButton;

    private OrbitalPhysics orbitalPhysics;
    private OrbitPathDisplay[] pathDisplays;
    private Thruster thruster;
    private GameObject bodies;

    private float pendingThrustPowerMilliN;
    private float pendingPulsePeriodSeconds;
    private float pendingPulseDurationSeconds;
    private bool pendingPeriodicEnabled;
    private bool hasInitializedInputs;

    void Awake()
    {
        CacheReferences();
    }

    void Start()
    {
        CacheReferences();
        BindInputFields();
        BindToggle();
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
        if (thrustPowerInputField != null)
            thrustPowerInputField.onEndEdit.RemoveListener(OnThrustPowerEndEdit);
        if (pulsePeriodInputField != null)
            pulsePeriodInputField.onEndEdit.RemoveListener(OnPulsePeriodEndEdit);
        if (pulseDurationInputField != null)
            pulseDurationInputField.onEndEdit.RemoveListener(OnPulseDurationEndEdit);
        if (periodicThrustToggle != null)
            periodicThrustToggle.onValueChanged.RemoveListener(OnPeriodicToggleChanged);
        if (runSimulationButton != null)
            runSimulationButton.onClick.RemoveListener(OnRunSimulationClicked);
    }

    void CacheReferences()
    {
        if (bodies == null)
            bodies = GameObject.Find("Bodies");

        if (orbitalPhysics == null && bodies != null)
            orbitalPhysics = bodies.GetComponent<OrbitalPhysics>();

        if ((pathDisplays == null || pathDisplays.Length == 0) && bodies != null)
            pathDisplays = bodies.GetComponentsInChildren<OrbitPathDisplay>(true);

        if (thruster == null && orbitalPhysics != null && orbitalPhysics.satellite != null)
            thruster = orbitalPhysics.satellite.thruster;
        if (thruster == null)
            thruster = FindFirstObjectByType<Thruster>();

        if (runSimulationButton == null)
        {
            GameObject runButtonObject = GameObject.Find("RunSimulationButton");
            if (runButtonObject != null)
                runSimulationButton = runButtonObject.GetComponent<Button>();
        }

        if (thrustPowerInputField != null &&
            pulsePeriodInputField != null &&
            pulseDurationInputField != null &&
            periodicThrustToggle != null)
            return;

        GameObject rightPanel = GameObject.Find("RightPanel");
        if (rightPanel == null) return;

        Transform thrusterCardContents = rightPanel.transform.Find("Contents/Thruster/Contents");
        if (thrusterCardContents == null) return;

        if (thrustPowerInputField == null)
            thrustPowerInputField = FindInputField(thrusterCardContents, "Thruster Power");
        if (pulsePeriodInputField == null)
            pulsePeriodInputField = FindInputField(thrusterCardContents, "Pulse Period");
        if (pulseDurationInputField == null)
            pulseDurationInputField = FindInputField(thrusterCardContents, "Pulse Duration");

        if (thrustPowerLabelText == null)
            thrustPowerLabelText = FindLabelText(thrusterCardContents, "Thruster Power");
        if (periodicThrustToggle == null)
            periodicThrustToggle = thrusterCardContents.GetComponentInChildren<Toggle>(true);

        if (thrustPowerLabelText != null)
            thrustPowerLabelText.text = "Thruster Power (mN)";
    }

    TMP_InputField FindInputField(Transform parent, string rowName)
    {
        Transform row = parent.Find(rowName);
        if (row == null) return null;

        Transform input = row.Find("InputField (TMP)");
        if (input == null) return null;

        return input.GetComponent<TMP_InputField>();
    }

    TMP_Text FindLabelText(Transform parent, string rowName)
    {
        Transform row = parent.Find(rowName);
        if (row == null) return null;

        Transform label = row.Find("Name");
        if (label == null) return null;

        return label.GetComponent<TMP_Text>();
    }

    void BindInputFields()
    {
        if (thrustPowerInputField != null)
        {
            thrustPowerInputField.onEndEdit.RemoveListener(OnThrustPowerEndEdit);
            thrustPowerInputField.onEndEdit.AddListener(OnThrustPowerEndEdit);
        }

        if (pulsePeriodInputField != null)
        {
            pulsePeriodInputField.onEndEdit.RemoveListener(OnPulsePeriodEndEdit);
            pulsePeriodInputField.onEndEdit.AddListener(OnPulsePeriodEndEdit);
        }

        if (pulseDurationInputField != null)
        {
            pulseDurationInputField.onEndEdit.RemoveListener(OnPulseDurationEndEdit);
            pulseDurationInputField.onEndEdit.AddListener(OnPulseDurationEndEdit);
        }
    }

    void BindToggle()
    {
        if (periodicThrustToggle == null)
            return;

        periodicThrustToggle.onValueChanged.RemoveListener(OnPeriodicToggleChanged);
        periodicThrustToggle.onValueChanged.AddListener(OnPeriodicToggleChanged);
    }

    void BindRunButton()
    {
        if (runSimulationButton == null)
            return;

        runSimulationButton.onClick.RemoveListener(OnRunSimulationClicked);
        runSimulationButton.onClick.AddListener(OnRunSimulationClicked);
    }

    void PopulateInputsFromSimulation()
    {
        if (thruster == null)
            return;

        pendingThrustPowerMilliN = Mathf.Max(0f, thruster.thrustPower_N * MillinewtonsPerNewton);
        pendingPulsePeriodSeconds = Mathf.Max(0f, thruster.thrustPeriod_s);
        pendingPulseDurationSeconds = Mathf.Max(0f, thruster.thrustDuration_s);
        pendingPeriodicEnabled = thruster.periodicThrustEnabled;

        if (thrustPowerInputField != null)
            thrustPowerInputField.text = pendingThrustPowerMilliN.ToString("0.###", CultureInfo.InvariantCulture);
        if (pulsePeriodInputField != null)
            pulsePeriodInputField.text = pendingPulsePeriodSeconds.ToString("0.###", CultureInfo.InvariantCulture);
        if (pulseDurationInputField != null)
            pulseDurationInputField.text = pendingPulseDurationSeconds.ToString("0.###", CultureInfo.InvariantCulture);

        bool periodicAllowed = pendingPulsePeriodSeconds > 0f && pendingPulseDurationSeconds > 0f;
        if (periodicThrustToggle != null)
            periodicThrustToggle.SetIsOnWithoutNotify(periodicAllowed && pendingPeriodicEnabled);
        else
            pendingPeriodicEnabled = periodicAllowed;

        hasInitializedInputs =
            thrustPowerInputField != null &&
            pulsePeriodInputField != null &&
            pulseDurationInputField != null;
    }

    void OnThrustPowerEndEdit(string input)
    {
        pendingThrustPowerMilliN = Mathf.Max(0f, ParseOrDefault(input, pendingThrustPowerMilliN));
        if (thrustPowerInputField != null)
            thrustPowerInputField.text = pendingThrustPowerMilliN.ToString("0.###", CultureInfo.InvariantCulture);
    }

    void OnPulsePeriodEndEdit(string input)
    {
        pendingPulsePeriodSeconds = Mathf.Max(0f, ParseOrDefault(input, pendingPulsePeriodSeconds));
        if (pulsePeriodInputField != null)
            pulsePeriodInputField.text = pendingPulsePeriodSeconds.ToString("0.###", CultureInfo.InvariantCulture);

        EnforcePeriodicRules();
    }

    void OnPulseDurationEndEdit(string input)
    {
        pendingPulseDurationSeconds = Mathf.Max(0f, ParseOrDefault(input, pendingPulseDurationSeconds));
        if (pulseDurationInputField != null)
            pulseDurationInputField.text = pendingPulseDurationSeconds.ToString("0.###", CultureInfo.InvariantCulture);

        EnforcePeriodicRules();
    }

    void OnPeriodicToggleChanged(bool isOn)
    {
        pendingPeriodicEnabled = isOn;
        EnforcePeriodicRules();
    }

    void EnforcePeriodicRules()
    {
        bool periodicAllowed = pendingPulsePeriodSeconds > 0f && pendingPulseDurationSeconds > 0f;
        if (periodicThrustToggle == null)
            pendingPeriodicEnabled = periodicAllowed;
        else if (!periodicAllowed)
            pendingPeriodicEnabled = false;

        if (periodicThrustToggle != null && periodicThrustToggle.isOn != pendingPeriodicEnabled)
            periodicThrustToggle.SetIsOnWithoutNotify(pendingPeriodicEnabled);
    }

    void OnRunSimulationClicked()
    {
        CacheReferences();
        if (thruster == null)
            return;

        SyncPendingValuesFromInputs();
        EnforcePeriodicRules();

        thruster.thrustPower_N = Mathf.Max(0f, pendingThrustPowerMilliN / MillinewtonsPerNewton);
        thruster.thrustPeriod_s = Mathf.Max(0f, pendingPulsePeriodSeconds);
        thruster.thrustDuration_s = Mathf.Max(0f, pendingPulseDurationSeconds);
        thruster.periodicThrustEnabled = pendingPeriodicEnabled;
        OrbitalPhysics.newThrust = true;

        if (pathDisplays == null)
            return;

        foreach (OrbitPathDisplay pathDisplay in pathDisplays)
        {
            if (pathDisplay == null)
                continue;
            pathDisplay.RecomputePath();
        }
    }

    void SyncPendingValuesFromInputs()
    {
        if (thrustPowerInputField != null)
            pendingThrustPowerMilliN = Mathf.Max(0f, ParseOrDefault(thrustPowerInputField.text, pendingThrustPowerMilliN));
        if (pulsePeriodInputField != null)
            pendingPulsePeriodSeconds = Mathf.Max(0f, ParseOrDefault(pulsePeriodInputField.text, pendingPulsePeriodSeconds));
        if (pulseDurationInputField != null)
            pendingPulseDurationSeconds = Mathf.Max(0f, ParseOrDefault(pulseDurationInputField.text, pendingPulseDurationSeconds));
    }

    float ParseOrDefault(string textValue, float defaultValue)
    {
        if (string.IsNullOrWhiteSpace(textValue))
            return defaultValue;

        if (float.TryParse(textValue, NumberStyles.Float, CultureInfo.InvariantCulture, out float invariantValue))
            return invariantValue;

        if (float.TryParse(textValue, NumberStyles.Float, CultureInfo.CurrentCulture, out float currentValue))
            return currentValue;

        return defaultValue;
    }
}
