using System.Collections;
using UnityEngine;

public class ClimateManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private DemoMode demoMode;
    [SerializeField] private Light sunLight;

    [Header("Heatwave Audio")]
    [SerializeField] private AudioSource heatwaveAudio;
    [SerializeField] private float warningSoundDuration = 3f;

    private Coroutine warningSoundCoroutine;

    [Header("Heatwave Timing")]
    [SerializeField] private float heatwaveStartTime = 120f;
    [SerializeField] private float transitionDuration = 5f;

    [Header("Normal Skybox")]
    [SerializeField]
    private Color normalSkyTint =
        new Color32(128, 128, 128, 255);

    [SerializeField] private float normalSunSize = 0.06f;
    [SerializeField] private float normalSunConvergence = 3f;
    [SerializeField] private float normalAtmosphereThickness = 1.1f;
    [SerializeField] private float normalSkyExposure = 1f;

    [Header("Extreme Heatwave Skybox")]
    [SerializeField]
    private Color extremeSkyTint =
        new Color32(255, 128, 0, 255);

    [SerializeField] private float extremeSunSize = 0.12f;
    [SerializeField] private float extremeSunConvergence = 3f;
    [SerializeField] private float extremeAtmosphereThickness = 1.4f;
    [SerializeField] private float extremeSkyExposure = 0.7f;

    [Header("Lighting")]
    [SerializeField]
    private Color extremeSunColor =
        new Color32(255, 208, 160, 255);

    [SerializeField] private float extremeIntensityMultiplier = 1.8f;

    [Header("Atmosphere")]
    [SerializeField]
    private Color heatFogColor =
        new Color32(227, 216, 197, 255);

    [SerializeField] private float extremeFogStart = 40f;
    [SerializeField] private float extremeFogEnd = 180f;

    [Header("Demo Controls")]
    [SerializeField] private KeyCode nextStageKey = KeyCode.F7;
    [SerializeField] private KeyCode resetStageKey = KeyCode.F8;

    [Header("Runtime Status")]
    [SerializeField] private int currentStage = 0;

    [Range(0f, 1f)]
    [SerializeField] private float climateSeverity = 0f;

    public int CurrentStage => currentStage;

    public bool IsHeatwave => currentStage == 1;

    public float ClimateSeverity => climateSeverity;

    public string StageName =>
        IsHeatwave ? "Extreme Heatwave" : "Normal Conditions";

    private int demoStage = -1;

    private Material originalSkybox;
    private Material runtimeSkybox;

    private Color originalSunColor;
    private float originalSunIntensity;

    private bool originalFog;
    private FogMode originalFogMode;
    private Color originalFogColor;
    private float originalFogStart;
    private float originalFogEnd;

    private void Start()
    {
        if (gameManager == null)
            gameManager = GameManager.Instance;

        if (demoMode == null)
            demoMode = FindFirstObjectByType<DemoMode>();

        if (sunLight == null)
            sunLight = RenderSettings.sun;

        if (heatwaveAudio == null)
            heatwaveAudio = GetComponent<AudioSource>();

        if (heatwaveAudio != null)
        {
            heatwaveAudio.playOnAwake = false;
            heatwaveAudio.loop = false;
            heatwaveAudio.Stop();
        }

        if (sunLight != null)
        {
            originalSunColor = sunLight.color;
            originalSunIntensity = sunLight.intensity;
        }

        originalFog = RenderSettings.fog;
        originalFogMode = RenderSettings.fogMode;
        originalFogColor = RenderSettings.fogColor;
        originalFogStart = RenderSettings.fogStartDistance;
        originalFogEnd = RenderSettings.fogEndDistance;

        InitializeSkybox();

        currentStage = 0;
        climateSeverity = 0f;
        demoStage = -1;

        ApplyClimate(0f);
    }

    private void InitializeSkybox()
    {
        originalSkybox = RenderSettings.skybox;

        if (originalSkybox == null ||
            originalSkybox.shader.name != "Skybox/Procedural")
        {
            Debug.LogWarning(
                "ClimateManager requires a Procedural Skybox."
            );

            return;
        }

        runtimeSkybox = new Material(originalSkybox);
        runtimeSkybox.name = "Runtime Climate Skybox";

        RenderSettings.skybox = runtimeSkybox;
    }

    private void LateUpdate()
    {
        if (gameManager == null || !gameManager.IsPlaying)
            return;

        float elapsedTime =
            gameManager.GameDuration - gameManager.RemainingTime;

        int naturalStage =
            elapsedTime >= heatwaveStartTime ? 1 : 0;

        bool isDemo =
            demoMode != null && demoMode.IsOn;

        bool instantChange = false;

        if (isDemo)
        {
            if (Input.GetKeyDown(nextStageKey))
            {
                demoStage = 1;
                instantChange = true;
            }

            if (Input.GetKeyDown(resetStageKey))
            {
                demoStage = 0;
                instantChange = true;
            }
        }
        else
        {
            demoStage = -1;
        }

        int previousStage = currentStage;

        currentStage =
            isDemo && demoStage >= 0
                ? demoStage
                : naturalStage;

        // Play the warning only when entering the heatwave.
        if (previousStage != currentStage)
        {
            if (currentStage == 1)
                PlayHeatwaveWarning();
            else
                StopHeatwaveWarning();
        }

        float targetSeverity =
            currentStage == 1 ? 1f : 0f;

        if (instantChange)
        {
            climateSeverity = targetSeverity;
        }
        else
        {
            climateSeverity = Mathf.MoveTowards(
                climateSeverity,
                targetSeverity,
                Time.deltaTime /
                Mathf.Max(0.01f, transitionDuration)
            );
        }

        ApplyClimate(climateSeverity);
    }

    private void ApplyClimate(float severity)
    {
        ApplySkybox(severity);
        ApplyLighting(severity);
        ApplyFog(severity);
    }

    private void ApplySkybox(float severity)
    {
        if (runtimeSkybox == null)
            return;

        runtimeSkybox.SetColor(
            "_SkyTint",
            Color.Lerp(
                normalSkyTint,
                extremeSkyTint,
                severity
            )
        );

        runtimeSkybox.SetFloat(
            "_SunSize",
            Mathf.Lerp(
                normalSunSize,
                extremeSunSize,
                severity
            )
        );

        runtimeSkybox.SetFloat(
            "_SunSizeConvergence",
            Mathf.Lerp(
                normalSunConvergence,
                extremeSunConvergence,
                severity
            )
        );

        runtimeSkybox.SetFloat(
            "_AtmosphereThickness",
            Mathf.Lerp(
                normalAtmosphereThickness,
                extremeAtmosphereThickness,
                severity
            )
        );

        runtimeSkybox.SetFloat(
            "_Exposure",
            Mathf.Lerp(
                normalSkyExposure,
                extremeSkyExposure,
                severity
            )
        );
    }

    private void ApplyLighting(float severity)
    {
        if (sunLight == null)
            return;

        sunLight.color = Color.Lerp(
            originalSunColor,
            extremeSunColor,
            severity
        );

        sunLight.intensity = Mathf.Lerp(
            originalSunIntensity,
            originalSunIntensity * extremeIntensityMultiplier,
            severity
        );
    }

    private void ApplyFog(float severity)
    {
        if (severity <= 0f)
        {
            RenderSettings.fog = originalFog;
            RenderSettings.fogMode = originalFogMode;
            RenderSettings.fogColor = originalFogColor;
            RenderSettings.fogStartDistance = originalFogStart;
            RenderSettings.fogEndDistance = originalFogEnd;

            return;
        }

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;

        RenderSettings.fogColor = Color.Lerp(
            originalFogColor,
            heatFogColor,
            severity
        );

        RenderSettings.fogStartDistance = Mathf.Lerp(
            originalFog && originalFogMode == FogMode.Linear
                ? originalFogStart : 150f,
            extremeFogStart,
            severity
        );

        RenderSettings.fogEndDistance = Mathf.Lerp(
            originalFog && originalFogMode == FogMode.Linear
                ? originalFogEnd : 500f,
            extremeFogEnd,
            severity
        );
    }

    // Heatwave warning audio
    private void PlayHeatwaveWarning()
    {
        if (heatwaveAudio == null)
            return;

        StopHeatwaveWarning();

        if (warningSoundDuration <= 0f)
            return;

        heatwaveAudio.Play();

        warningSoundCoroutine =
            StartCoroutine(StopWarningAfterDelay());
    }

    private IEnumerator StopWarningAfterDelay()
    {
        yield return new WaitForSecondsRealtime(
            warningSoundDuration
        );

        if (heatwaveAudio != null)
            heatwaveAudio.Stop();

        warningSoundCoroutine = null;
    }

    private void StopHeatwaveWarning()
    {
        if (warningSoundCoroutine != null)
        {
            StopCoroutine(warningSoundCoroutine);
            warningSoundCoroutine = null;
        }

        if (heatwaveAudio != null)
            heatwaveAudio.Stop();
    }

    private void OnDisable()
    {
        StopHeatwaveWarning();
    }

    private void OnDestroy()
    {
        if (runtimeSkybox != null)
        {
            if (RenderSettings.skybox == runtimeSkybox)
                RenderSettings.skybox = originalSkybox;

            Destroy(runtimeSkybox);
        }
    }
}