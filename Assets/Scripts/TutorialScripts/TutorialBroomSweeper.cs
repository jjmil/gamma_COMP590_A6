using UnityEngine;

public class TutorialBroomSweeper : MonoBehaviour
{
    public TutorialSweepingPuzzleManager puzzleManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Splatter"))
        {
            Destroy(other.gameObject);
            puzzleManager.CleanSplatter();
        }
    }
}