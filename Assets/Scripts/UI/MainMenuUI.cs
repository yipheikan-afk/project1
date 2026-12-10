
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private GameManager gameManager;

    [Header("Player References")]
    [SerializeField] private FirstPersonLook playerLook;

    [Header("Main Menu")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private TMP_Text missionText;
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;

    [Header("Pause Menu")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    private GameManager.GameState previousState;
    private bool stateInitialized;

    private void Awake()
    {
        startButton.onClick.AddListener(StartGame);
        quitButton.onClick.AddListener(QuitGame);

        if (resumeButton != null)
            resumeButton.onClick.AddListener(
                gameManager.ResumeGame
            );

        if (restartButton != null)
            restartButton.onClick.AddListener(
                gameManager.RestartGame
            );

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(
                gameManager.ReturnToMainMenu
            );
    }

    private void Start()
    {
        UpdateMissionText();
    }

    private void LateUpdate()
    {
        HandlePauseInput();

        GameManager.GameState state =
            gameManager.CurrentState;

        if (!stateInitialized || state != previousState)
        {
            ApplyGameState(state);

            previousState = state;
            stateInitialized = true;
        }

        if (state == GameManager.GameState.Ready)
        {
            startButton.interactable = gameManager.CanStart;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void StartGame()
    {
        gameManager.StartGame();
    }

    private void UpdateMissionText()
    {
        float minutes = gameManager.GameDuration / 60f;
        float target = gameManager.RequiredHealthyRate;

    
    }

    private void HandlePauseInput()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (pausePanel == null)
            return;

        if (gameManager.CurrentState ==
            GameManager.GameState.Playing)
        {
            gameManager.PauseGame();
        }
        else if (gameManager.CurrentState ==
                 GameManager.GameState.Paused)
        {
            gameManager.ResumeGame();
        }
    }

    private void ApplyGameState(GameManager.GameState state)
    {
        bool ready =
            state == GameManager.GameState.Ready;

        bool paused =
            state == GameManager.GameState.Paused;

        mainMenuPanel.SetActive(ready);

        if (pausePanel != null)
            pausePanel.SetActive(paused);

        if (ready)
        {
            mainMenuPanel.transform.SetAsLastSibling();
            SetPlayerControl(false);
        }
        else if (paused)
        {
            pausePanel.transform.SetAsLastSibling();
            SetPlayerControl(false);
        }
        else if (state == GameManager.GameState.Playing)
        {
            SetPlayerControl(true);
        }
    }

    private void SetPlayerControl(bool enabled)
    {
        if (playerLook != null)
            playerLook.enabled = enabled;

        Cursor.lockState = enabled
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !enabled;
    }

    private void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
