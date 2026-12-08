
using UnityEngine;

public class BroomSweeper : MonoBehaviour
{
    public SweepingPuzzleManager puzzleManager;

    private void OnTriggerEnter(Collider other)
    {
        // Adds to budget when splatter is cleaned
        if (other.CompareTag("Splatter"))
        {
            Destroy(other.gameObject);
            puzzleManager.CleanSplatter();
        }
    }
}
