using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialInstructions : MonoBehaviour
{
    public TMP_Text instructionText;
    public Button nextButton;

    private int stage = 0;
    private bool sweepingComplete = false;
    private bool ghostDisposed = false;

    private string[] instructions =
    {
        "Welcome to your first day as the janitor at the Adamczeski Museum of Art. Your job is to keep the place safe and clean.",

        "The red painting in this room is haunted. In other rooms, you will need to identify the haunted painting yourself.",

        "Grab one of the green paintings and throw it into the trash.",

        "Throwing away a normal painting deducts money from your budget. Be careful! If you cost the museum too much, you'll get fired!",

        "Now grab the red painting and throw it into the trash.",

        "Oh no! A ghost has escaped from the haunted painting. Grab the ghost and throw it into the trash!",

        "Great job! You got rid of the ghost.",

        "You can earn money back by cleaning up messes around the museum.",

        "Grab the broom and try sweeping the floor!",

        "Tutorial complete! Grab the exit door to start your first shift."
    };

    void Start()
    {
        ShowInstruction();
    }

    public void NextInstruction()
    {
        Debug.Log("Next button clicked! Stage: " + stage);
        if (stage == 2 || stage == 4 || stage == 5 || stage == 8)
            return;

        Advance();
    }

    private void Advance()
    {
        if (stage < instructions.Length - 1)
        {
            stage++;

            if (stage == 5 && ghostDisposed)
            {
                stage++;
            }

            if (stage == 8 && sweepingComplete)
            {
                stage++;
            }

            ShowInstruction();
        }
    }

    private void ShowInstruction()
    {
        instructionText.text = instructions[stage];

        nextButton.gameObject.SetActive(
            stage != 2 &&
            stage != 4 &&
            stage != 5 &&
            stage != 8 &&
            stage != 9
        );
    }

    public void PaintingDisposed(bool haunted)
    {
        if (CanDisposePainting(haunted))
        {
            Advance();
        }
    }

    public void GhostDisposed()
    {
        ghostDisposed = true;

        if (stage == 5)
        {
            Advance();
        }
    }

    public void SweepingCompleted()
    {
        sweepingComplete = true;

        if (stage == 8)
        {
            Advance();
        }
    }

    public bool CanDisposePainting(bool haunted)
    {
        return (stage == 2 && !haunted) ||
               (stage == 4 && haunted);
    }

    public bool IsTutorialComplete()
    {
        return stage == instructions.Length - 1;
    }
}