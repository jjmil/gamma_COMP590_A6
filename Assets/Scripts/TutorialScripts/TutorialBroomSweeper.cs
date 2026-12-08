using UnityEngine;

public class TutorialBroomSweeper : MonoBehaviour
{
    public TutorialSweepingPuzzleManager puzzleManager;
    public AudioSource audioSource;
    public AudioClip sweepSound;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Splatter"))
        {
            audioSource.PlayOneShot(sweepSound);

            Destroy(other.gameObject);
            puzzleManager.CleanSplatter();
        }
    }
}