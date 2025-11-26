using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; 
using UnityEngine.SceneManagement; 

// Make sure the C# file name is GameManager.cs
public class GameManager : MonoBehaviour
{
    // === PUBLIC VARIABLES (ASSIGN IN INSPECTOR) ===
    // 0 = Rock, 1 = Paper, 2 = Scissors
    [Tooltip("Drag the Rock, Paper, and Scissors sprites here in that exact order (0=Rock, 1=Paper, 2=Scissors).")]
    public List<Sprite> buttonSprite; 
    
    // MODIFIED: Changed from 'Text' to 'TMP_Text' for TextMeshPro compatibility
    [Tooltip("Assign a TextMeshPro Text object here to display the result (Win/Lose/Draw)")]
    public TMP_Text resultText; 

    [Tooltip("The TextMeshPro Text object displaying the player's score (yourScore).")]
    public TMP_Text yourScoreText; 

    [Tooltip("The TextMeshPro Text object displaying the computer's score (comScore).")]
    public TMP_Text comScoreText; 
    
    // EXISTING: Reference to the Pause Panel GameObject
    [Tooltip("The UI Panel that appears when the game is paused.")]
    public GameObject pausePanel; 
    
    // EXISTING: Reference to the TMP_Text for tracking rounds
    [Tooltip("The TextMeshPro Text object displaying the current round (e.g., 1/10).")]
    public TMP_Text chanceText; 

    // NEW: Reference to the End Game Panel
    [Tooltip("The UI Panel that appears when the game ends (after MAX_ROUNDS).")]
    public GameObject endGamePanel; 

    // NEW: Reference to the text component on the End Game Panel
    [Tooltip("The TextMeshPro Text object on the EndGamePanel displaying the final result.")]
    public TMP_Text finalResultText; 


    // === GAME CONSTANTS ===
    private const int MAX_ROUNDS = 10; // Max rounds constant

    // === PRIVATE VARIABLES ===
    private Image yourImageObj;
    private Image comImageObj;

    // Textual names for the choices, matching the index order (0, 1, 2)
    private string[] choiceNames = { "Rock", "Paper", "Scissors" }; 

    // Use these to track the current choices by index: 0=Rock, 1=Paper, 2=Scissors
    private int playerChoiceIndex = -1;
    private int computerChoiceIndex = -1;
    
    // Score variables
    private int playerScore = 0;
    private int computerScore = 0;
    
    // NEW: Round tracking
    private int currentRound = 0; // Current round starts at 0

    // --- Start Method (Initialization and Error Check) ---
    void Start()
    {
        // Find player and computer image objects by their names in the scene
        yourImageObj = GameObject.Find("YourImage")?.GetComponent<Image>();
        comImageObj = GameObject.Find("ComImage")?.GetComponent<Image>();
        
        // Initial setup for the result text and error check (Now using TMP_Text)
        if (resultText != null)
        {
             resultText.text = "Game Starts";
        } else {
             Debug.LogError("ERROR: resultText (TMP_Text) is not assigned! Please drag the corresponding TextMeshPro component into the slot.");
        }

        // Initialize score display and error check
        if (yourScoreText != null)
        {
            yourScoreText.text = playerScore.ToString();
        } else {
            Debug.LogError("ERROR: yourScoreText is not assigned! Please drag the corresponding TextMeshPro component into the slot.");
        }

        if (comScoreText != null)
        {
            comScoreText.text = computerScore.ToString();
        } else {
             Debug.LogError("ERROR: comScoreText is not assigned! Please drag the corresponding TextMeshPro component into the slot.");
        }
        
        // Initialize chance/round display and error check
        if (chanceText != null)
        {
            // Display 0/10 initially
            chanceText.text = $"{currentRound}/{MAX_ROUNDS}"; 
        } else {
            Debug.LogError("ERROR: chanceText (TMP_Text) is not assigned! Please drag the corresponding TextMeshPro component into the slot.");
        }

        // Initial state: Ensure the game is running (timeScale = 1)
        Time.timeScale = 1f;

        // Hide Pause Panel
        if (pausePanel != null)
        {
            pausePanel.SetActive(false); 
        } else {
            Debug.LogError("ERROR: Pause Panel is not assigned. Please drag the PausePanel GameObject into the slot.");
        }
        
        // NEW: Hide End Game Panel
        if (endGamePanel != null)
        {
            endGamePanel.SetActive(false); 
        } else {
            Debug.LogError("ERROR: End Game Panel is not assigned. Please drag the EndGamePanel GameObject into the slot.");
        }

        // Existing error checks
        if (yourImageObj == null)
            Debug.LogError("ERROR: Could not find 'YourImage' or it has no Image component! Did you name it correctly?");

        if (comImageObj == null)
            Debug.LogError("ERROR: Could not find 'ComImage' or it has no Image component! Did you name it correctly?");

        if (buttonSprite.Count < 3)
            Debug.LogError("ERROR: buttonSprite list needs 3 sprites (Rock, Paper, Scissors)! Please drag them into the list in the Inspector.");
    }
    
    // --- Pause/Resume/Menu Management ---

    /// <summary>
    /// Stops the game, displays the PausePanel.
    /// </summary>
    public void PauseGame()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
            Time.timeScale = 0f; // Pauses physics and updates
            Debug.Log("Game Paused (TimeScale = 0).");
        }
    }

    /// <summary>
    /// Resumes the game, hides the PausePanel.
    /// </summary>
    public void ResumeGame()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
            Time.timeScale = 1f; // Resumes normal speed
            Debug.Log("Game Resumed (TimeScale = 1).");
        }
    }

    /// <summary>
    /// Loads the main menu scene (assumed index 0). Resets timeScale first.
    /// </summary>
    public void ReturnToMenu()
    {
        // IMPORTANT: Must reset timeScale before loading a new scene
        Time.timeScale = 1f; 
        // Assuming StartScene (Main Menu) is the first scene (index 0) in the build settings
        SceneManager.LoadScene(0); 
        Debug.Log("Returning to Main Menu (Scene 0).");
    }

    /// <summary>
    /// Restarts the current game scene. Resets timeScale first.
    /// </summary>
    public void RestartGame()
    {
        // IMPORTANT: Must reset timeScale before loading a new scene
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Debug.Log("Restarting current scene.");
    }

    // --- Computer Logic ---
    void RandomComChoice()
    {
        if (buttonSprite.Count < 3) return;

        // Random.Range is exclusive for the max int, so we use Count (which should be 3)
        int randomIndex = Random.Range(0, buttonSprite.Count);
        
        // Set the computer's sprite
        comImageObj.sprite = buttonSprite[randomIndex];
        
        // Store the computer's choice index
        computerChoiceIndex = randomIndex;

        Debug.Log("Computer chose index: " + randomIndex);
    }
    
    // --- Winner Determination Logic ---
    void DetermineWinner()
    {
        string result = "";
        
        // Safety check to ensure choices were made
        if (playerChoiceIndex == -1) {
            result = "Error: Please select a choice first.";
            if (resultText != null) { resultText.text = result; }
            return;
        }

        // Get the names of the choices for the result message
        string playerChoiceName = choiceNames[playerChoiceIndex];
        string computerChoiceName = choiceNames[computerChoiceIndex];
        
        // Draw condition:
        if (playerChoiceIndex == computerChoiceIndex)
        {
            result = $"It's a Draw! Both chose.";
        }
        // Win conditions for the player (R-S, P-R, S-P)
        else if (
            (playerChoiceIndex == 0 && computerChoiceIndex == 2) || // Rock (0) beats Scissors (2)
            (playerChoiceIndex == 1 && computerChoiceIndex == 0) || // Paper (1) beats Rock (0)
            (playerChoiceIndex == 2 && computerChoiceIndex == 1)    // Scissors (2) beats Paper (1)
        )
        {
            result = $"You Win!!";
            
            // Increment Player Score and update TextMeshPro
            playerScore++;
            if (yourScoreText != null)
            {
                yourScoreText.text = playerScore.ToString();
            }
        }
        // Loss condition (everything else)
        else
        {
            result = $" You Lose! Computer's Win.";
            
            // Increment Computer Score and update TextMeshPro
            computerScore++;
            if (comScoreText != null)
            {
                comScoreText.text = computerScore.ToString();
            }
        }
        
        // Update the UI Text element
        if (resultText != null)
        {
            resultText.text = result;
        }
        
        // NEW: Check for game end after determining the winner
        if (currentRound >= MAX_ROUNDS)
        {
            EndGame();
        }
    }

    /// <summary>
    /// Handles the end of the game after MAX_ROUNDS are played.
    /// </summary>
    private void EndGame()
    {
        // 1. Freeze the game
        Time.timeScale = 0f; 
        
        // 2. Determine the final message
        string finalMessage = "--- FINAL SCORE ---\n";
        
        if (playerScore > computerScore)
        {
            finalMessage += $"You Win!";
        }
        else if (computerScore > playerScore)
        {
            finalMessage += $"Computer Win???";
        }
        else
        {
            finalMessage += "Can't even win to a Computer";
        }
        
        // 3. Display the message on the End Game Panel and show the panel
        if (endGamePanel != null && finalResultText != null)
        {
            finalResultText.text = finalMessage;
            endGamePanel.SetActive(true); // Show the end game panel
            
            // Show a simple message on the main screen result text
            if (resultText != null)
            {
                resultText.text = "GAME OVER. See results on final screen.";
            }
        }
        else if (resultText != null)
        {
            // Fallback if the panel/text is not assigned in the Inspector
            resultText.text = finalMessage;
        }

        Debug.Log("Game over condition reached. Final Score: Player " + playerScore + " - Computer " + computerScore);
    }


    // --- Player Button Click Handler (Uses GameObject name) ---
    public void OnClicked(GameObject buttonObject)
    {
        // NEW CHECK: Prevent interaction if the game is paused OR the max rounds are reached
        if (Time.timeScale == 0f || currentRound >= MAX_ROUNDS) 
        {
            Debug.Log("Interaction blocked: Game paused or game over.");
            return;
        }
        
        // 1. Determine the player's choice index based on the button's name
        int tempPlayerChoiceIndex = -1; // Use temporary variable for validation
        
        switch (buttonObject.name)
        {
            case "rock button":
            case "Rock": 
                tempPlayerChoiceIndex = 0;
                break;
            case "paper button":
            case "Paper":
                tempPlayerChoiceIndex = 1;
                break;
                
            case "scissor button":
            case "Scissors":
                tempPlayerChoiceIndex = 2;
                break;
            default:
                Debug.LogError("Button name does not match expected RPS names: " + buttonObject.name);
                return; // Stop execution if choice is invalid
        }
        
        // If a valid move was made, proceed:
        playerChoiceIndex = tempPlayerChoiceIndex;

        // 2. Increment the round count and update the UI
        currentRound++;
        if (chanceText != null)
        {
            chanceText.text = $"{currentRound}/{MAX_ROUNDS}";
        }
        
        // 3. Set the player's sprite
        if (playerChoiceIndex >= 0 && playerChoiceIndex < buttonSprite.Count)
        {
            yourImageObj.sprite = buttonSprite[playerChoiceIndex];
        }

        // 4. Trigger the computer's move
        RandomComChoice();
        
        // 5. Determine the game outcome (This will also check for EndGame)
        DetermineWinner();
        
        Debug.Log("Player successfully selected choice index: " + playerChoiceIndex + " via button: " + buttonObject.name + ". Round: " + currentRound);
    }
    
    // --- Scene Management Functions ---

    /// <summary>
    /// Loads the main game scene. Should be called from the "Start Game" button.
    /// Assumes the game scene is the next scene in the build order.
    /// </summary>
    public void StartGame()
    {
        // We will assume the game scene is the next scene in the build order.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        Debug.Log("Attempting to load next scene...");
    }


    public void QuitGame()
    {
        Debug.Log("Application Quit!");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}