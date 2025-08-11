using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

[DefaultExecutionOrder(-100)]
public class ThreeRulesGameManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text scoreText;
    public TMP_Text messageText;
    public TMP_Text attemptsText;
    public TMP_Text ruleText;
    public TMP_Text timerText; 
    public Button resetButton;
    public Button nextLevelButton;

    [Header("Three Rules Settings")]
    public int maxAttempts = 3;
    public float timeLimit = 180f; 
    public Color[] cellColors = { Color.red, Color.blue, Color.green };

    [Header("Audio")]
    public AudioClip successSound;
    public AudioClip failSound;
    public AudioClip clickSound;

    
    public static ThreeRulesGameManager Instance;
    private int currentScore = 0;
    private int attemptsLeft;
    private int currentLevel = 1;
    private float timeRemaining;
    public bool gameActive = true;

    
    private GridManager gridManager;
    private AudioSource audioSource;

    
    private GameRule currentRule;

    public enum GameRule
    {
        CrossPattern, 
        ThreeInRow, 
        TrianglePattern, 
        LPattern, 
        ThreeCorners, 
        DiagonalThree 
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        InitializeGame();
    }

    void Update()
    {
        
        if (gameActive && timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimerDisplay(); 

            if (timeRemaining <= 0)
            {
                TimeUp();
            }
        }
    }

    void InitializeGame()
    {
        
        gridManager = FindFirstObjectByType<GridManager>();
        if (gridManager == null)
        {
            Debug.LogError("GridManager not found in the scene. Please add a GridManager object.");
            return;
        }

        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        
        if (resetButton != null)
            resetButton.onClick.AddListener(ResetLevel);

        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.AddListener(NextLevel);
            nextLevelButton.gameObject.SetActive(false);
        }

        
        StartCoroutine(InitializeGameDelayed());
    }

    
    private System.Collections.IEnumerator InitializeGameDelayed()
    {
        yield return null; 

        
        if (gridManager != null)
        {
            gridManager.EnsureGridInitialized();
        }

        StartLevel();
    }

    void StartLevel()
    {
        attemptsLeft = maxAttempts;
        timeRemaining = timeLimit;
        gameActive = true;
        currentRule = (GameRule)((currentLevel - 1) % Enum.GetValues(typeof(GameRule)).Length);

        if (gridManager != null)
        {
            gridManager.EnsureGridInitialized();
            gridManager.ResetGrid();
            ApplyLevelSettings();
        }
        else
        {
            Debug.LogError("GridManager is null in StartLevel!");
        }

        UpdateUI();
        ShowCurrentRule();

        Debug.Log($"Level {currentLevel} started. Attempts: {attemptsLeft}, Time: {timeRemaining}");
    }

    void ApplyLevelSettings()
    {
        if (currentLevel > 3)
        {
            RandomizeCellColors();
        }
    }

    void RandomizeCellColors()
    {
        Debug.Log("Randomizing cell colors for advanced levels");
    }

    public void OnCellChanged()
    {
        if (!gameActive) return;

        currentScore += 10;

        if (CheckCurrentRuleWin())
        {
            WinLevel();
        }
        

        UpdateUI();
        PlaySound(clickSound);
    }

    
    bool ShouldCheckForWrongMove()
    {
       
        return false;
    }

    public void OnWrongMove()
    {
        if (!gameActive) return;

        attemptsLeft--;
        Debug.Log($"Wrong move! Attempts left: {attemptsLeft}");

        if (attemptsLeft <= 0)
        {
            LoseLevel();
        }
        else
        {
            ShowMessage($"Wrong move! {attemptsLeft} attempts remaining.");
            PlaySound(failSound);
        }

        UpdateUI();
    }

    bool CheckCurrentRuleWin()
    {
        if (gridManager == null) return false;

        switch (currentRule)
        {
            case GameRule.CrossPattern:
                return gridManager.CheckWinCondition();
            case GameRule.ThreeInRow:
                return CheckThreeInRow();
            case GameRule.TrianglePattern:
                return CheckTrianglePattern();
            case GameRule.LPattern:
                return CheckLPattern();
            case GameRule.ThreeCorners:
                return CheckThreeCorners();
            case GameRule.DiagonalThree:
                return CheckDiagonalThree();
            default:
                return false;
        }
    }

    bool CheckThreeInRow()
    {
        for (int x = 0; x < gridManager.gridWidth; x++)
        {
            for (int y = 0; y < gridManager.gridHeight; y++)
            {
                if (x <= gridManager.gridWidth - 3)
                {
                    if (IsMarked(x, y) && IsMarked(x + 1, y) && IsMarked(x + 2, y))
                        return true;
                }
                if (y <= gridManager.gridHeight - 3)
                {
                    if (IsMarked(x, y) && IsMarked(x, y + 1) && IsMarked(x, y + 2))
                        return true;
                }
            }
        }
        return false;
    }

    bool CheckTrianglePattern()
    {
        for (int x = 1; x < gridManager.gridWidth - 1; x++)
        {
            for (int y = 1; y < gridManager.gridHeight - 1; y++)
            {
                if (IsMarked(x, y) && IsMarked(x - 1, y - 1) && IsMarked(x + 1, y - 1))
                    return true;
            }
        }
        return false;
    }

    bool CheckLPattern()
    {
        for (int x = 0; x < gridManager.gridWidth - 1; x++)
        {
            for (int y = 0; y < gridManager.gridHeight - 1; y++)
            {
                
                if (IsMarked(x, y + 1) && IsMarked(x, y) && IsMarked(x + 1, y))
                    return true;
            }
        }
        return false;
    }

    bool CheckThreeCorners()
    {
        int lastX = gridManager.gridWidth - 1;
        int lastY = gridManager.gridHeight - 1;
        int markedCorners = 0;

        if (IsMarked(0, 0)) markedCorners++;
        if (IsMarked(lastX, 0)) markedCorners++;
        if (IsMarked(0, lastY)) markedCorners++;
        if (IsMarked(lastX, lastY)) markedCorners++;

        return markedCorners >= 3;
    }

    bool CheckDiagonalThree()
    {
        for (int i = 0; i <= gridManager.gridWidth - 3; i++)
        {
            for (int j = 0; j <= gridManager.gridHeight - 3; j++)
            {
                
                if (IsMarked(i, j) && IsMarked(i + 1, j + 1) && IsMarked(i + 2, j + 2))
                    return true;
                
                if (IsMarked(i + 2, j) && IsMarked(i + 1, j + 1) && IsMarked(i, j + 2))
                    return true;
            }
        }
        return false;
    }

    bool IsMarked(int x, int y)
    {
        if (x < 0 || x >= gridManager.gridWidth || y < 0 || y >= gridManager.gridHeight)
            return false;

        EnhancedPuzzleCell cell = gridManager.GetCell(x, y);
        return cell != null && cell.isMarked;
    }

    void WinLevel()
    {
        gameActive = false; 
        currentScore += Mathf.RoundToInt(timeRemaining * 2);
        ShowMessage($"Level {currentLevel} Complete! Press Next Level to continue.");

        
        Debug.Log("Playing success sound...");
        PlaySound(successSound);

        
        if (nextLevelButton != null)
        {
            nextLevelButton.gameObject.SetActive(true);
            Debug.Log("Next level button activated");

            
            nextLevelButton.onClick.RemoveAllListeners();
            nextLevelButton.onClick.AddListener(NextLevel);
        }

        UpdateUI();
        Debug.Log($"Level {currentLevel} won! Game active: {gameActive}");
    }

    void LoseLevel()
    {
        gameActive = false;
        attemptsLeft--; 

        if (attemptsLeft > 0)
        {
            ShowMessage($"Level failed! {attemptsLeft} attempts remaining. Try again!");
            Debug.Log($"Level lost. Attempts remaining: {attemptsLeft}");
        }
        else
        {
            ShowMessage("Game Over! No more attempts!");
            Debug.Log("Game Over - no attempts left!");
            
            StartCoroutine(RestartGameAfterDelay());
        }

        
        Debug.Log("Playing fail sound...");
        PlaySound(failSound);

        UpdateUI();
    }

    void TimeUp()
    {
        gameActive = false;
        attemptsLeft--; 

        if (attemptsLeft > 0)
        {
            ShowMessage($"Time's up! {attemptsLeft} attempts remaining. Try again!");
            Debug.Log($"Time up. Attempts remaining: {attemptsLeft}");
            
            StartCoroutine(RestartLevelAfterDelay());
        }
        else
        {
            ShowMessage("Game Over! No more attempts!");
            Debug.Log("Game Over - time up and no attempts left!");
            
            StartCoroutine(RestartGameAfterDelay());
        }

        Debug.Log("Playing fail sound (time up)...");
        PlaySound(failSound);

        UpdateUI();
    }

    void ShowCurrentRule()
    {
        string ruleDescription = currentRule switch
        {
            GameRule.CrossPattern => "Create a cross pattern in the center",
            GameRule.ThreeInRow => "Make 3 cells in a row (horizontal or vertical)",
            GameRule.TrianglePattern => "Form a triangle with 3 cells",
            GameRule.LPattern => "Create an L-shape with connected cells",
            GameRule.ThreeCorners => "Mark any 3 corners of the grid",
            GameRule.DiagonalThree => "Make 3 cells in diagonal line",
            _ => "Complete the pattern!"
        };

        if (ruleText != null)
            ruleText.text = $"Rule: {ruleDescription}";

        ShowMessage($"Level {currentLevel}: {ruleDescription}");
    }

    
    void UpdateTimerDisplay()
    {
        if (timerText != null && timeRemaining > 0)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            timerText.text = $"Time: {minutes:00}:{seconds:00}";
        }
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {currentScore}";

        if (attemptsText != null)
            attemptsText.text = $"Attempts: {attemptsLeft}";

        
        UpdateTimerDisplay();
    }

    void ShowMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;

        Debug.Log($"Game Message: {message}");
    }

    
    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            Debug.Log($"Attempting to play sound: {clip.name}");
            audioSource.volume = 0.5f; 
            audioSource.PlayOneShot(clip);
        }
        else
        {
            if (audioSource == null) Debug.LogWarning("AudioSource is null!");
            if (clip == null) Debug.LogWarning("AudioClip is null!");
        }
    }

    
    public void ResetLevel()
    {
        Debug.Log("Resetting level...");
        
        StartLevel();
    }

    
    IEnumerator RestartLevelAfterDelay()
    {
        yield return new WaitForSeconds(2f); 
        ResetLevel();
    }

    
    IEnumerator RestartGameAfterDelay()
    {
        yield return new WaitForSeconds(3f); 
        ResetGame();
    }

    
    public void NextLevel()
    {
        Debug.Log($"NextLevel button clicked! Current level: {currentLevel}");

        if (!gameActive)
        {
            Debug.Log("Game is not active, starting next level...");
            currentLevel++;
            Debug.Log($"Level incremented to: {currentLevel}");

            if (nextLevelButton != null)
            {
                nextLevelButton.gameObject.SetActive(false);
                Debug.Log("Next level button hidden");
            }

            StartLevel();
        }
        else
        {
            Debug.LogWarning("Cannot proceed to next level - game is still active!");
        }
    }

    
    public void ResetGame()
    {
        Debug.Log("Resetting entire game...");
        currentLevel = 1;
        currentScore = 0;
        attemptsLeft = maxAttempts; 

        if (nextLevelButton != null)
            nextLevelButton.gameObject.SetActive(false);

        StartLevel();
    }
}
