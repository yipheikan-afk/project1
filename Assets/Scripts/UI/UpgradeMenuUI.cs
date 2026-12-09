
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeMenuUI : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private UpgradeManager upgradeManager;
    [SerializeField] private ScoreManager scoreManager;

    [Header("Player References")]
    [SerializeField] private FirstPersonLook playerLook;

    [Header("Menu References")]
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private TMP_Text availablePointsText;

    [Header("Upgrade Info Texts")]
    [SerializeField] private TMP_Text capacityInfoText;
    [SerializeField] private TMP_Text movementInfoText;
    [SerializeField] private TMP_Text refillInfoText;

    [Header("Buttons")]
    [SerializeField] private Button capacityButton;
    [SerializeField] private Button movementButton;
    [SerializeField] private Button refillButton;
    [SerializeField] private Button closeButton;

    [SerializeField] private TMP_Text carryInfoText;
    [SerializeField] private Button carryButton;
    private TMP_Text carryButtonText;

    private TMP_Text capacityButtonText;
    private TMP_Text movementButtonText;
    private TMP_Text refillButtonText;

    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;
    private bool previousLookEnabled;

    public bool IsOpen => upgradePanel.activeSelf;

    private void Awake()
    {
        capacityButtonText =
            capacityButton.GetComponentInChildren<TMP_Text>(true);

        movementButtonText =
            movementButton.GetComponentInChildren<TMP_Text>(true);

        refillButtonText =
            refillButton.GetComponentInChildren<TMP_Text>(true);

        capacityButton.onClick.AddListener(BuyCapacity);
        movementButton.onClick.AddListener(BuyMovement);
        refillButton.onClick.AddListener(BuyRefill);
        closeButton.onClick.AddListener(CloseMenu);

        if (carryButton != null)
        {
            carryButtonText = carryButton.GetComponentInChildren<TMP_Text>(true);
            carryButton.onClick.AddListener(BuyCarry);
        }
    }

    private void Start()
    {
        upgradePanel.SetActive(false);
    }

    public void OpenMenu()
    {
        if (IsOpen || !gameManager.BeginUpgrade())
            return;

        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;

        if (playerLook != null)
        {
            previousLookEnabled = playerLook.enabled;
            playerLook.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        upgradePanel.SetActive(true);

        RefreshUI();
    }

    public void CloseMenu()
    {
        if (!IsOpen)
            return;

        upgradePanel.SetActive(false);

        if (playerLook != null)
            playerLook.enabled = previousLookEnabled;

        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;

        gameManager.EndUpgrade();
    }

    private void BuyCapacity()
    {
        upgradeManager.UpgradeCapacity();
        RefreshUI();
    }

    private void BuyMovement()
    {
        upgradeManager.UpgradeMovement();
        RefreshUI();
    }

    private void BuyRefill()
    {
        upgradeManager.UpgradeRefill();
        RefreshUI();
    }

    private void RefreshUI()
    {
        availablePointsText.text =
            $"Available Points: {scoreManager.AvailablePoints} P";

        RefreshUpgrade(
            "Water Capacity",
            upgradeManager.CapacityLevel,
            upgradeManager.CurrentCapacity,
            upgradeManager.CapacityIncrease,
            upgradeManager.CapacityCost,
            "",
            capacityInfoText,
            capacityButton,
            capacityButtonText
        );

        RefreshUpgrade(
            "Movement Speed",
            upgradeManager.MovementLevel,
            upgradeManager.CurrentMovement,
            upgradeManager.MovementIncrease,
            upgradeManager.MovementCost,
            "",
            movementInfoText,
            movementButton,
            movementButtonText
        );

        RefreshUpgrade(
            "Refill Speed",
            upgradeManager.RefillLevel,
            upgradeManager.CurrentRefill,
            upgradeManager.RefillIncrease,
            upgradeManager.RefillCost,
            "/s",
            refillInfoText,
            refillButton,
            refillButtonText
        );

        if (carryButton != null && carryInfoText != null && carryButtonText != null)
        {
            RefreshUpgrade(
                "Carry Capacity",
                upgradeManager.CarryLevel,
                upgradeManager.CurrentCarry,
                upgradeManager.CarryIncrease,
                upgradeManager.CarryCost,
                "",
                carryInfoText,
                carryButton,
                carryButtonText
            );
        }
    }

    private void RefreshUpgrade(
        string upgradeName,
        int level,
        float currentValue,
        float increase,
        int cost,
        string unit,
        TMP_Text infoText,
        Button button,
        TMP_Text buttonText)
    {
        int maxLevel = upgradeManager.MaxUpgradeLevel;

        bool isMaxLevel = level >= maxLevel;
        bool canAfford = scoreManager.AvailablePoints >= cost;

        string valueText = isMaxLevel
            ? $"{currentValue:0.##}{unit} (MAX)"
            : $"{currentValue:0.##}{unit} -> " +
              $"{currentValue + increase:0.##}{unit}";

        infoText.text =
            $"{upgradeName}\n" +
            $"Level {level} / {maxLevel}\n" +
            valueText;

        button.interactable = !isMaxLevel && canAfford;

        buttonText.text = isMaxLevel
            ? "MAX LEVEL"
            : $"Upgrade - {cost} P";
    }


    private void BuyCarry()
    {
        upgradeManager.UpgradeCarry();
        RefreshUI();
    }

}
