using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class SpeedUIController : MonoBehaviour
{
    private Slider speedSlider;
    private TMP_Text speedValueText;
    private Button playSimulationButton;
    private TMP_Text playSimulationButtonText;
    private OrbitalPhysics orbitalPhysics;
    private GameObject bodies;
    private bool simulationPlaying = false;

    void Awake()
    {
        CacheReferences();
    }

    void Start()
    {
        InitializeSliderBinding();
        InitializePlayButtonBinding();
        ApplySimulationSpeedState();
    }

    void OnDestroy()
    {
        if (speedSlider != null)
            speedSlider.onValueChanged.RemoveListener(OnSpeedSliderChanged);
        if (playSimulationButton != null)
            playSimulationButton.onClick.RemoveListener(OnPlaySimulationClicked);
    }

    void CacheReferences()
    {
        if (speedSlider == null)
        {
            GameObject bottomBar = GameObject.Find("BottomBar");
            if (bottomBar != null)
            {
                Transform speedGroup = bottomBar.transform.Find("Speed");
                if (speedGroup != null)
                    speedSlider = speedGroup.GetComponentInChildren<Slider>(true);
            }
        }

        if (speedValueText == null && speedSlider != null && speedSlider.transform.parent != null)
        {
            Transform numberTextTransform = speedSlider.transform.parent.Find("Number");
            if (numberTextTransform != null)
                speedValueText = numberTextTransform.GetComponent<TMP_Text>();
        }

        if (orbitalPhysics == null)
        {
            if (bodies == null)
                bodies = GameObject.Find("Bodies");

            if (bodies != null)
                orbitalPhysics = bodies.GetComponent<OrbitalPhysics>();
        }

        if (playSimulationButton == null)
        {
            GameObject playButtonObject = GameObject.Find("PlaySimulationButton");
            if (playButtonObject != null)
                playSimulationButton = playButtonObject.GetComponent<Button>();
        }

        if (playSimulationButtonText == null && playSimulationButton != null)
            playSimulationButtonText = playSimulationButton.GetComponentInChildren<TMP_Text>(true);
    }

    void InitializeSliderBinding()
    {
        CacheReferences();
        if (speedSlider == null) return;

        speedSlider.onValueChanged.RemoveListener(OnSpeedSliderChanged);
        speedSlider.onValueChanged.AddListener(OnSpeedSliderChanged);
        OnSpeedSliderChanged(speedSlider.value);
    }

    void OnSpeedSliderChanged(float value)
    {
        if (orbitalPhysics != null)
            orbitalPhysics.speedFactor = value;

        ApplySimulationSpeedState();

        if (speedValueText != null)
            speedValueText.text = $"x{Mathf.RoundToInt(value)}";
    }

    void InitializePlayButtonBinding()
    {
        CacheReferences();
        if (playSimulationButton == null) return;

        playSimulationButton.onClick.RemoveListener(OnPlaySimulationClicked);
        playSimulationButton.onClick.AddListener(OnPlaySimulationClicked);
        UpdatePlayButtonLabel();
    }

    void OnPlaySimulationClicked()
    {
        if (!simulationPlaying && orbitalPhysics != null && orbitalPhysics.HasReachedRuntimeLimit())
        {
            ApplySimulationSpeedState();
            UpdatePlayButtonLabel();
            return;
        }

        simulationPlaying = !simulationPlaying;
        ApplySimulationSpeedState();
        UpdatePlayButtonLabel();
    }

    void Update()
    {
        if (simulationPlaying && orbitalPhysics != null && orbitalPhysics.HasReachedRuntimeLimit())
        {
            simulationPlaying = false;
            ApplySimulationSpeedState();
            UpdatePlayButtonLabel();
        }
    }

    void ApplySimulationSpeedState()
    {
        float selectedSpeed = speedSlider != null ? speedSlider.value : 0f;
        Time.timeScale = simulationPlaying ? selectedSpeed : 0f;
    }

    void UpdatePlayButtonLabel()
    {
        if (playSimulationButtonText == null) return;
        playSimulationButtonText.text = simulationPlaying ? "Pause Simulation" : "Play Simulation";
    }

    public void ResetPlaybackToPaused()
    {
        simulationPlaying = false;
        ApplySimulationSpeedState();
        UpdatePlayButtonLabel();
    }
}
