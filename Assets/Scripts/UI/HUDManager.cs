
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private CropTracker cropTracker;

    [Header("UI References")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private TMP_Text cropText;

    [Header("Crop References")]
    [SerializeField] private TMP_Text cropCountText;
    [SerializeField] private TMP_Text burningText;

    [Header("Water References")]
    [SerializeField] private WaterSprayer waterSprayer;
    [SerializeField] private TMP_Text waterText;
    [SerializeField] private Slider waterSlider;

    [Header("Equipment References")]
    [SerializeField] private UpgradeManager upgradeManager;
    [SerializeField] private TMP_Text capacityLevelText;
    [SerializeField] private TMP_Text movementLevelText;
    [SerializeField] private TMP_Text refillLevelText;

    [Header("Delivery References")]
    [SerializeField] private TMP_Text deliveredText;
    [SerializeField] private TMP_Text carryLevelText;

    private void Update()
    {
        UpdateTimer();
        UpdatePoints();
        UpdateCropRate();
        UpdateDelivered();
        UpdateWater();
        UpdateEquipment();
    }

    private void UpdateTimer()
    {
        int seconds = Mathf.CeilToInt(gameManager.RemainingTime);

        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;

        timerText.text = $"{minutes:00}:{remainingSeconds:00}";

        timerText.color = seconds <= 30
            ? new Color32(255, 100, 100, 255)
            : Color.white;
    }

    private void UpdatePoints()
    {
        pointsText.text = scoreManager.AvailablePoints.ToString();
    }

    private void UpdateCropRate()
    {
        if (!cropTracker.IsInitialized)
            return;

        float rate = gameManager.CurrentState == GameManager.GameState.Finished
            ? gameManager.FinalHealthyRate
            : cropTracker.HealthyRate;

        float target = gameManager.RequiredHealthyRate;

        cropText.text = $"{rate:F1}%";

        if (rate >= target + 15f)
            cropText.color = new Color32(168, 223, 148, 255);
        else if (rate >= target)
            cropText.color = new Color32(255, 218, 119, 255);
        else
            cropText.color = new Color32(255, 100, 100, 255);

        if (cropCountText != null)
            cropCountText.text =
                $"{cropTracker.HealthyCrops} / {cropTracker.TotalCrops} Crops";

        if (burningText != null)
            burningText.text =
                $"Burning: {cropTracker.BurningCrops}";
    }

    private void UpdateWater()
    {
        if (waterSprayer == null || waterText == null || waterSlider == null)
            return;

        int currentWater = Mathf.CeilToInt(waterSprayer.Water);
        int maxWater = Mathf.CeilToInt(waterSprayer.maxWater);

        waterText.text = $"{currentWater} / {maxWater}";
        waterSlider.value = waterSprayer.WaterPercent;
    }

    private void UpdateEquipment()
    {
        if (upgradeManager == null)
            return;

        UpdateEquipmentLevel(
            capacityLevelText,
            "Water Capacity",
            upgradeManager.CapacityLevel
        );

        UpdateEquipmentLevel(
            movementLevelText,
            "Movement Speed",
            upgradeManager.MovementLevel
        );

        UpdateEquipmentLevel(
            refillLevelText,
            "Refill Speed",
            upgradeManager.RefillLevel
        );

                UpdateEquipmentLevel(
            carryLevelText,
            "Carry Capacity",
            upgradeManager.CarryLevel
        );
    }

    private void UpdateEquipmentLevel(
        TMP_Text levelText,
        string equipmentName,
        int level)
    {
        if (levelText == null)
            return;

        bool isMaxLevel = level >= upgradeManager.MaxUpgradeLevel;

        levelText.text = isMaxLevel
            ? $"{equipmentName}: MAX"
            : $"{equipmentName}: Lv. {level}";

        if (isMaxLevel)
            levelText.color = new Color32(255, 218, 119, 255);
        else if (level > 0)
            levelText.color = new Color32(168, 223, 148, 255);
        else
            levelText.color = Color.white;
    }

    private void UpdateDelivered()
    {
        if (deliveredText == null)
            return;

        int delivered = scoreManager.DeliveredCrops;
        int target = gameManager.DeliveryTarget;

        deliveredText.text = $"Delivered: {delivered} / {target}";

        deliveredText.color = delivered >= target
            ? new Color32(168, 223, 148, 255)
            : Color.white;
    }

}
