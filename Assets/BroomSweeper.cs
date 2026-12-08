
using UnityEngine;

public class BroomSweeper : MonoBehaviour
{
    public SweepingPuzzleManager puzzleManager;
    public AudioSource audioSource;
    public AudioClip sweepSound;

    private void OnTriggerEnter(Collider other)
    {
        // Adds to budget when splatter is cleaned
        if (other.CompareTag("Splatter"))
        {
            audioSource.PlayOneShot(sweepSound);
            Destroy(other.gameObject);
            puzzleManager.CleanSplatter();
        }
    }
}
