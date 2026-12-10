
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultUI : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private CropTracker cropTracker;
    [SerializeField] private ScoreManager scoreManager;

    [Header("Player References")]
    [SerializeField] private FirstPersonLook playerLook;

    [Header("Result Panel")]
    [SerializeField] private GameObject resultPanel;

    [Header("Result Texts")]
    [SerializeField] private TMP_Text resultTitleText;
    [SerializeField] private TMP_Text resultMessageText;
    [SerializeField] private TMP_Text finalRateText;
    [SerializeField] private TMP_Text targetRateText;
    [SerializeField] private TMP_Text statisticsText;

    [Header("Result Slider")]
    [SerializeField] private Slider finalRateSlider;
    [SerializeField] private Image finalRateFill;

    [Header("Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    private bool resultShown;

    private void Awake()
    {
        restartButton.onClick.AddListener(
            gameManager.RestartGame
        );

        mainMenuButton.onClick.AddListener(
            gameManager.ReturnToMainMenu
        );

        mainMenuButton.interactable = true;
    }

    private void Start()
    {
        resultPanel.SetActive(false);
        resultShown = false;
    }

    private void Update()
    {
        if (!resultShown &&
            gameManager.CurrentState ==
            GameManager.GameState.Finished)
        {
            ShowResult();
        }
    }

    private void ShowResult()
    {
        resultShown = true;

        bool victory =
            gameManager.Result ==
            GameManager.GameResult.Victory;

        Color resultColor = victory
            ? new Color32(168, 223, 148, 255)
            : new Color32(255, 100, 100, 255);

        resultTitleText.text =
            victory ? "VICTORY" : "DEFEAT";

        resultTitleText.color = resultColor;

        int delivered = scoreManager.DeliveredCrops;
        int deliveryTarget = gameManager.DeliveryTarget;
        bool farmOk = gameManager.FinalHealthyRate >= gameManager.RequiredHealthyRate;
        bool targetOk = delivered >= deliveryTarget;

        resultMessageText.text = victory
    ? "You protected the farm and delivered enough crops!"
    : cropTracker.AllCropsBurnt
        ? "All crops on the farm were burnt!"
        : (!farmOk && !targetOk)
            ? "Too much of the farm burned and not enough crops were delivered."
            : !targetOk
                ? "You did not deliver enough crops to the house."
                : "Too much of the farm was lost to the fire.";

        float finalRate = gameManager.FinalHealthyRate;

        finalRateText.text = $"{finalRate:F1}%";
        finalRateText.color = resultColor;

        targetRateText.text =
            $"Target: {gameManager.RequiredHealthyRate:0.##}%";

        finalRateSlider.value = finalRate / 100f;
        finalRateFill.color = resultColor;

        statisticsText.text =
            $"Crops Delivered: {delivered} / {deliveryTarget}\n" +
            $"Healthy Crops: {cropTracker.HealthyCrops} / {cropTracker.TotalCrops}\n" +
            $"Burning Crops: {cropTracker.BurningCrops}\n" +
            $"Destroyed Crops: {cropTracker.DestroyedCrops}\n" +
            $"Successful Rescues: {cropTracker.SavedCount}\n" +
            $"Total Score: {scoreManager.TotalScore}\n" +
            $"Remaining Points: {scoreManager.AvailablePoints}";

        if (playerLook != null)
            playerLook.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        resultPanel.transform.SetAsLastSibling();
        resultPanel.SetActive(true);
    }
}
