using UnityEngine;

public class TutorialGhostDisposal : MonoBehaviour
{
    public GameObject trash;
    public TutorialInstructions tutorialInstructions;

    private void OnTriggerEnter(Collider other)
    {
        if (other == trash.GetComponent<CapsuleCollider>())
        {
            tutorialInstructions.GhostDisposed();
            Destroy(gameObject);
        }
    }
}