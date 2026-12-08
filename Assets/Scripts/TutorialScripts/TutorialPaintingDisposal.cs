using UnityEngine;

public class TutorialPaintingDisposal : MonoBehaviour
{
    public bool haunted;
    public GameObject trash;
    public GameObject ghost;
    public TutorialInstructions tutorialInstructions;

    private void OnTriggerEnter(Collider other)
    {
        if (other == trash.GetComponent<CapsuleCollider>())
        {
            if (!tutorialInstructions.CanDisposePainting(haunted))
            {
                Debug.Log("You cannot dispose of this painting yet!");
                return;
            }

            if (haunted)
            {
                ghost.SetActive(true);
            }

            tutorialInstructions.PaintingDisposed(haunted);
            Destroy(gameObject);
        }
    }
}