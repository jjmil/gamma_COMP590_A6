
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int totalPuzzles = 4;
    public int completedPuzzles = 0;
    public TMP_Text[] scoreTextArray;

    public float timeLimit = 600f;
    private float timeRemaining;
    private bool gameStarted = false;
    private bool gameOver = false;
    private bool ghostPresent = false;

    private HashSet<string> completedPuzzleIDs = new HashSet<string>();

    private void Start()
    {
        timeRemaining = timeLimit;
        gameStarted = true;
        UpdateScoreboard();
    }

    private void Update()
    {
        if (!gameStarted || gameOver)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            gameOver = true;

            foreach (TMP_Text scoreText in scoreTextArray)
            {
                scoreText.text = "YOU'RE FIRED!!!!";
                scoreText.color = Color.red;
                Debug.Log("TIME'S UP! YOU LOST!");
            }
            

            Invoke(nameof(RestartGame), 5f);
            return;
        }

        UpdateScoreboard();
    }

    public void CompletePuzzle()
    {
        if (!gameStarted || gameOver)
            return;

        //if (!completedPuzzleIDs.Add(puzzleID))
        //    return;

        completedPuzzles++;

        Debug.Log("Puzzles completed: " + completedPuzzles);

        UpdateScoreboard();
    }

    public void ChangeBudget(float amount)
    {
        timeRemaining += amount;
    }

    public void GhostStatus(bool present)
    {
        ghostPresent = present;
    }

    private void UpdateScoreboard()
    {
        string exitStatus = "";
        if (completedPuzzles < 2)
        {
            exitStatus = "DOOR 1 LOCKED";
        }
        else if (completedPuzzles < 4)
        {
            exitStatus = "DOOR 1 UNLOCKED";
        }
        else if (completedPuzzles < 6)
        {
            exitStatus = "DOOR 2 UNLOCKED";
        }
        else if (completedPuzzles < 8)
        {
            exitStatus = "DOOR 3 UNLOCKED";
        }
        else if (completedPuzzles >= 8)
        {
            exitStatus = "EXIT UNLOCKED";
        }

        //int minutes = Mathf.FloorToInt(timeRemaining / 60*60);
        //int seconds = Mathf.FloorToInt(timeRemaining % 60);
        int seconds = Mathf.FloorToInt(timeRemaining / 60 * 60);

        //string timer = minutes.ToString("00") + ":"
        //+ seconds.ToString("00");
        string timer = "$" + seconds.ToString();
        string ghostWarning = ghostPresent ? "WARNING: PARANORMAL PRESENCE DETECTED\n" +
            "BUDGET WILL BE DEDUCTED UNTIL CONDITIONS IMPROVE\n" : "";

        //scoreText.text = ghostWarning + "TASKS COMPLETED\n"
        //    + completedPuzzles + " / " + totalPuzzles
        //    + "\n\nBUDGET REMAINING\n" + timer
        //    + "\n\n" + exitStatus;
        if (ghostPresent)
        {
            foreach (TMP_Text scoreText in scoreTextArray)
            {
                scoreText.text = ghostWarning
            + "\nBUDGET REMAINING\n" + timer
            + "\n\n";
                scoreText.color = Color.red;
                scoreText.fontSize = 24;
            }
        }
        else
        {
            foreach (TMP_Text scoreText in scoreTextArray)
            {
                scoreText.text = "TASKS COMPLETED\n"
            + completedPuzzles + " / " + totalPuzzles
            + "\n\nBUDGET REMAINING\n" + timer
            + "\n\n" + exitStatus;
                scoreText.color = Color.green;
            }
        }
    }

    public void ShowWinScreen()
    {
        if (!gameStarted || gameOver ||
            completedPuzzles < totalPuzzles)
            return;

        gameOver = true;

        int seconds = Mathf.FloorToInt(timeRemaining / 60 * 60);
        string timer = "$" + seconds.ToString();
        foreach (TMP_Text scoreText in scoreTextArray)
        {
            if (seconds >= 700)
            {
                scoreText.text = "YOU MADE " + timer + "!\n\nYOU HAVE PROVEN YOURSELF TO BE A PERFECTLY SUBSERVIENT EMPLOYEE!";
            }
            else if (seconds >= 500)
            {
                scoreText.text = "YOU MADE " + timer + "!\n\nYOUR PERFORMANCE WAS ADEQUATE!";
            }
            else if (seconds >= 300)
            {
                scoreText.text = "YOU MADE " + timer + "!\n\nYOUR PERFORMANCE WAS PATHETIC!";
            }
            else
            {
                scoreText.text = "YOU MADE " + timer + "!\n\nPLEASE NEVER COME BACK!";
            }

        }

        Debug.Log("YOU ESCAPED! YOU WIN!");
    }

    public void ResetSeconds()
    {
        timeRemaining = timeLimit;
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
