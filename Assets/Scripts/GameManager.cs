using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour


{
    private bool gameActive = true;
    public GamePhase currentPhase = GamePhase.Day;

    public static GameManager instance;
    public GameObject buildMenu;
    public Light directionalLight;

    public GameObject gameOverScreen;
    public GameObject victoryScreen;
    public TextMeshProUGUI gameOverDaysText;

    public enum GamePhase { Day, Build, Night }

    public int currentDay = 1;
    public float dayDuration = 120f;
    public float buildDuration = 60f;
    public float nightDuration = 180f;

    public TextMeshProUGUI phaseText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI dayText;

    public GameObject player;
    public WaveSpawner waveSpawner;
    public ResourceSpawner resourceSpawner;

    private float phaseTimer;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        StartDay();
    }

    void Update()
    {
        if (!gameActive) return;

        phaseTimer -= Time.deltaTime;
        UpdateTimerUI();

        if (phaseTimer <= 0)
        {
            phaseTimer = 0; // Prevent it from going negative
            NextPhase();
        }
    }

    void StartDay()
    {
        currentPhase = GamePhase.Day;
        phaseTimer = dayDuration;
        phaseText.text = "DAY - SCAVENGE";
        resourceSpawner.SpawnResources();
        Cursor.lockState = CursorLockMode.Locked;
        buildMenu.SetActive(false);
        directionalLight.enabled = true;
        directionalLight.intensity = 0.5f;
    }

    void StartBuild()
    {
        currentPhase = GamePhase.Build;
        phaseTimer = buildDuration;
        phaseText.text = "BUILD PHASE";
        Cursor.lockState = CursorLockMode.None;
        buildMenu.SetActive(true);
        directionalLight.enabled = true;
        directionalLight.intensity = 0.3f; // Dimmer, like dusk
        directionalLight.color = new Color(1f, 0.7f, 0.5f); // Orange sunset
    }

    void StartNight()
    {
        currentPhase = GamePhase.Night;
        phaseTimer = nightDuration;
        phaseText.text = "NIGHT - DEFEND";
        waveSpawner.StartWave(currentDay);
        Cursor.lockState = CursorLockMode.Locked;
        buildMenu.SetActive(false);
        directionalLight.enabled = false; // Pure darkness with only campfire
    }

    void NextPhase()
    {
        if (!gameActive || phaseTimer > 0) return;
        if (currentPhase == GamePhase.Day)
        {
            StartBuild();
        }
        else if (currentPhase == GamePhase.Build)
        {
            StartNight();
        }
        else if (currentPhase == GamePhase.Night)
        {
            Debug.Log("Incrementing day from " + currentDay + " to " + (currentDay + 1));
            currentDay++;
            dayText.text = "Day: " + currentDay;

            if (currentDay > 7)
            {
                Victory();
            }
            else
            {
                StartDay();
            }
        }
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(phaseTimer / 60f);
        int seconds = Mathf.FloorToInt(phaseTimer % 60f);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void Victory()
    {
        if (!gameActive) return;

        gameActive = false;
        Time.timeScale = 0f;
        victoryScreen.SetActive(true);
    }

    public void GameOver()
    {
        Debug.Log("GameOver called - current day is: " + currentDay);
        if (!gameActive) return; // Already game over, don't run again

        gameActive = false;
        Time.timeScale = 0f;
        gameOverScreen.SetActive(true);
        gameOverDaysText.text = "GAME OVER\nDied on Day " + currentDay;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}