using UnityEngine;

public class TutorialSweepingPuzzleManager : MonoBehaviour
{
    public int remainingSplatters = 3;
    public TutorialInstructions tutorialInstructions;

    public void CleanSplatter()
    {
        if (remainingSplatters <= 0)
            return;

        remainingSplatters--;

        Debug.Log("Splatters remaining: " + remainingSplatters);

        if (remainingSplatters == 0)
        {
            Debug.Log("TUTORIAL SWEEPING COMPLETE!");
            tutorialInstructions.SweepingCompleted();
        }
    }
}