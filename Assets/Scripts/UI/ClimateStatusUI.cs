using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClimateStatusUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ClimateManager climateManager;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text climateText;
    [SerializeField] private Image climateIcon;

    [Header("Display Settings")]
    [SerializeField] private float displayDuration = 3f;

    [Header("Warning Colors")]
    [SerializeField] private Color normalColor =
        new Color32(255, 225, 140, 255);

    [SerializeField] private Color heatwaveColor =
        new Color32(255, 148, 112, 255);

    private bool hasStarted;
    private bool previousHeatwave;
    private float remainingDisplayTime;

    private void Start()
    {
        if (climateManager == null)
            climateManager =
                FindFirstObjectByType<ClimateManager>();

        if (gameManager == null)
            gameManager = GameManager.Instance;

        if (climateText == null)
            climateText = GetComponent<TMP_Text>();

        SetVisible(false);
    }

    private void LateUpdate()
    {
        if (climateText == null ||
            climateManager == null ||
            gameManager == null)
            return;

        if (!gameManager.IsPlaying)
        {
            SetVisible(false);
            return;
        }

        bool isHeatwave = climateManager.IsHeatwave;

        // Show when the game starts or climate changes
        if (!hasStarted || isHeatwave != previousHeatwave)
        {
            hasStarted = true;
            previousHeatwave = isHeatwave;

            ShowWarning(isHeatwave);
            return;
        }

        // Hide after the display duration
        if (remainingDisplayTime > 0f)
        {
            remainingDisplayTime -= Time.deltaTime;

            SetVisible(remainingDisplayTime > 0f);
        }
        else
        {
            SetVisible(false);
        }
    }

    private void ShowWarning(bool isHeatwave)
    {
        remainingDisplayTime = displayDuration;

        Color currentColor = isHeatwave
            ? heatwaveColor
            : normalColor;

        if (climateIcon != null)
            climateIcon.color = currentColor;

        string hexColor =
            ColorUtility.ToHtmlStringRGB(currentColor);

        if (isHeatwave)
        {
            climateText.text =
                $"<color=#{hexColor}>EXTREME HEATWAVE</color>\n" +
                "<size=20>Extreme heat threatens the harvest!</size>";
        }
        else
        {
            climateText.text =
                $"<color=#{hexColor}>HEATWAVE WATCH</color>\n" +
                "<size=20>Protect crops to secure the food supply.</size>";
        }

        SetVisible(true);
    }

    private void SetVisible(bool visible)
    {
        if (climateText != null)
            climateText.enabled = visible;

        if (climateIcon != null)
            climateIcon.enabled = visible;
    }
}