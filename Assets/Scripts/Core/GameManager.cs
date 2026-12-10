
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState
    {
        Ready,
        Playing,
        Paused,
        Finished,
        Upgrading
    }

    public enum GameResult
    {
        None,
        Victory,
        Defeat
    }

    [Header("Game Settings")]
    [SerializeField] private float gameDuration = 300f;

    [Range(0f, 100f)]
    [SerializeField] private float requiredHealthyRate = 50f;

    [SerializeField] private int deliveryTarget = 50;
    public int DeliveryTarget => deliveryTarget;

    [Header("References")]
    [SerializeField] private CropTracker cropTracker;
    [SerializeField] private ScoreManager scoreManager;

    [Header("Runtime Status")]
    [SerializeField] private GameState currentState = GameState.Ready;
    [SerializeField] private float remainingTime;
    [SerializeField] private GameResult result = GameResult.None;
    [SerializeField] private float finalHealthyRate;

    private static bool autoStartNextGame;
    private bool isReloading;

    public GameState CurrentState => currentState;
    public float RemainingTime => remainingTime;
    public GameResult Result => result;
    public float FinalHealthyRate => finalHealthyRate;

    public float RequiredHealthyRate => requiredHealthyRate;
    public float GameDuration => gameDuration;

    public CropTracker Crops => cropTracker;
    public ScoreManager Score => scoreManager;

    public bool IsPlaying =>
        currentState == GameState.Playing;

    public bool CanStart =>
        cropTracker != null &&
        cropTracker.IsInitialized &&
        cropTracker.TotalCrops > 0;

    private void Awake()
    {
        Instance = this;

        currentState = GameState.Ready;
        remainingTime = gameDuration;
        result = GameResult.None;
        finalHealthyRate = 0f;

        Time.timeScale = 0f;
    }

    private IEnumerator Start()
    {
        if (cropTracker == null)
        {
            Debug.LogError("CropTracker is not assigned.");
            yield break;
        }

        yield return new WaitUntil(
            () => cropTracker.IsInitialized
        );

        bool shouldAutoStart = autoStartNextGame;
        autoStartNextGame = false;

        if (shouldAutoStart)
            StartGame();
    }

    private void Update()
    {
        if (!IsPlaying)
            return;

        remainingTime -= Time.deltaTime;


        if (scoreManager != null && scoreManager.DeliveredCrops >= deliveryTarget)
        {
            EndGame();
            return;
        }

        if (cropTracker != null && cropTracker.AllCropsBurnt)
        {
            EndGame();
            return;
        }

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            EndGame();
        }
    }

    public void StartGame()
    {
        if (currentState != GameState.Ready)
            return;

        if (!CanStart)
        {
            Debug.LogError("Crops are not initialized.");
            return;
        }

        remainingTime = gameDuration;
        result = GameResult.None;
        finalHealthyRate = 0f;

        currentState = GameState.Playing;
        Time.timeScale = 1f;

        Debug.Log("Game Started!");
    }

    public void EndGame()
    {
        if (!IsPlaying)
            return;

        currentState = GameState.Finished;

        finalHealthyRate = cropTracker.HealthyRate;

        int delivered = scoreManager != null ? scoreManager.DeliveredCrops : 0;
        bool allBurnt = cropTracker != null && cropTracker.AllCropsBurnt;
        bool farmOk = !allBurnt && finalHealthyRate >= requiredHealthyRate;
        bool targetOk = delivered >= deliveryTarget;
        result = (farmOk && targetOk) ? GameResult.Victory : GameResult.Defeat;

        if (result == GameResult.Victory)
            AudioManager.Instance?.PlayVictory();
        else
            AudioManager.Instance?.PlayDefeat();

        Time.timeScale = 0f;

        Debug.Log($"Game Finished: {result}");
        Debug.Log($"Healthy Crops: {finalHealthyRate:F1}%");
    }

    public bool BeginUpgrade()
    {
        if (!IsPlaying)
            return false;

        currentState = GameState.Upgrading;
        Time.timeScale = 0f;

        return true;
    }

    public void EndUpgrade()
    {
        if (currentState != GameState.Upgrading)
            return;

        currentState = GameState.Playing;
        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        if (!IsPlaying)
            return;

        currentState = GameState.Paused;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if (currentState != GameState.Paused)
            return;

        currentState = GameState.Playing;
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        ReloadGame(true);
    }

    public void ReturnToMainMenu()
    {
        ReloadGame(false);
    }

    private void ReloadGame(bool autoStart)
    {
        if (isReloading)
            return;

        int sceneIndex =
            SceneManager.GetActiveScene().buildIndex;

        if (sceneIndex < 0)
        {
            Debug.LogError("Scene is not in the Build Scene List.");
            return;
        }

        isReloading = true;
        autoStartNextGame = autoStart;

        Time.timeScale = 1f;

        SceneManager.LoadScene(sceneIndex);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void ExpireTimer()
    {
        if (!IsPlaying)
            return;

        remainingTime = 3f;
   
    }

}
