using UnityEngine;

public class DemoMode : MonoBehaviour
{
    [Header("Keys")]
    [SerializeField] private KeyCode toggleKey = KeyCode.F2;
    [SerializeField] private KeyCode addPointsKey = KeyCode.F3;
    [SerializeField] private KeyCode igniteKey = KeyCode.F4;
    [SerializeField] private KeyCode addCropsKey = KeyCode.F5;
    [SerializeField] private KeyCode ripenKey = KeyCode.F6;

    [Header("Easier settings while demo mode is on")]
    [SerializeField] private float fireIntervalMultiplier = 2f;
    [SerializeField] private float spreadMultiplier = 0.5f;
    [SerializeField] private float burnTimeMultiplier = 2f;
    [SerializeField] private float minWaterInDemo = 10f;
    [SerializeField] private float extraSpeed = 2f;

    [Header("Shortcut amounts")]
    [SerializeField] private int pointsToAdd = 50;
    [SerializeField] private int cropsToAdd = 10;
    [SerializeField] private float minIgniteDistance = 4f;

    [SerializeField] private KeyCode burnAllKey = KeyCode.F9;
    [SerializeField] private KeyCode expireTimerKey = KeyCode.F10;

    [Header("Display")]
    [SerializeField] private bool showLabel = true;

    public bool IsOn { get; private set; }

    FireSpawner fireSpawner;
    WaterSprayer waterSprayer;
    FirstPersonMovement movement;
    float origStartInterval, origMinInterval;
    GUIStyle style;

    void Awake()
    {
        Burnable.spreadScale = 1f;
        Burnable.burnTimeScale = 1f;
    }

    void Start()
    {
        fireSpawner = FindFirstObjectByType<FireSpawner>();
        waterSprayer = FindFirstObjectByType<WaterSprayer>();
        movement = FindFirstObjectByType<FirstPersonMovement>();

        if (fireSpawner != null)
        {
            origStartInterval = fireSpawner.startInterval;
            origMinInterval = fireSpawner.minInterval;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey)) SetDemo(!IsOn);
        if (!IsOn) return;

        GameManager gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying) return;

        if (Input.GetKeyDown(addPointsKey) && gm.Score != null)
            gm.Score.AddScore(pointsToAdd);

        if (Input.GetKeyDown(addCropsKey) && gm.Score != null)
            gm.Score.RegisterDelivery(cropsToAdd, 0);

        if (Input.GetKeyDown(igniteKey))
            IgniteNearPlayer();

        if (Input.GetKeyDown(ripenKey))
        {
            foreach (CropFruit cf in FindObjectsByType<CropFruit>(FindObjectsSortMode.None))
                cf.Ripen();
        }

        if (Input.GetKeyDown(burnAllKey))
            BurnAllCrops();

        if (Input.GetKeyDown(expireTimerKey))
            gm.ExpireTimer();

    }

    void SetDemo(bool on)
    {
        if (on == IsOn) return;
        IsOn = on;

        if (fireSpawner != null)
        {
            float m = on ? Mathf.Max(0.1f, fireIntervalMultiplier) : 1f;
            fireSpawner.startInterval = origStartInterval * m;
            fireSpawner.minInterval = origMinInterval * m;
        }

        Burnable.spreadScale = on ? spreadMultiplier : 1f;
        Burnable.burnTimeScale = on ? burnTimeMultiplier : 1f;

        if (waterSprayer != null)
            waterSprayer.minWater = on ? minWaterInDemo : 0f;

        if (movement != null)
        {
            float d = on ? extraSpeed : -extraSpeed;
            movement.speed += d;
            movement.runSpeed += d;
        }
    }

    void IgniteNearPlayer()
    {
        Vector3 p = waterSprayer != null ? waterSprayer.transform.position : Vector3.zero;
        Burnable best = null;
        float bestD = float.MaxValue;

        foreach (Burnable b in Burnable.All)
        {
            if (b.state != Burnable.State.Healthy) continue;
            Vector3 v = b.transform.position - p;
            v.y = 0f;
            float d = v.magnitude;
            if (d < minIgniteDistance || d >= bestD) continue;
            bestD = d;
            best = b;
        }

        if (best != null) best.Ignite();
    }

    void BurnAllCrops()
    {
        for (int i = Burnable.All.Count - 1; i >= 0; i--)
        {
            if (Burnable.All[i] != null)
                Burnable.All[i].ForceBurnOut();
        }
    }


    void OnGUI()
    {
        if (!showLabel || !IsOn) return;

        if (style == null)
            style = new GUIStyle(GUI.skin.label);

        style.fontSize = Mathf.RoundToInt(Screen.height * 0.018f);
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.UpperLeft;
        style.normal.textColor = new Color(1f, 0.85f, 0.3f);

        float line = style.fontSize * 1.5f;
        float x = 20f;
        float y = Screen.height * 0.4f;

        GUI.Label(new Rect(x, y, 300, line),
            "DEMO MODE (F2 to turn off)", style);

        GUI.Label(new Rect(x, y + line, 300, line),
            "F3 - Add points", style);

        GUI.Label(new Rect(x, y + line * 2, 300, line),
            "F4 - Spawn fire", style);

        GUI.Label(new Rect(x, y + line * 3, 300, line),
            "F5 - Add deliveries", style);

        GUI.Label(new Rect(x, y + line * 4, 300, line),
            "F6 - Ripen fruit", style);

        GUI.Label(new Rect(x, y + line * 5, 300, line),
            "F7 - Extreme heatwave", style);

        GUI.Label(new Rect(x, y + line * 6, 300, line),
            "F8 - Reset climate", style);

        GUI.Label(new Rect(x, y + line * 7, 300, line),
            "F9 - Burn all crops", style);

        GUI.Label(new Rect(x, y + line * 8, 300, line),
            "F10 - End timer", style);

    }
}