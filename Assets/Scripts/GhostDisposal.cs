
using UnityEngine;

public class GhostDisposal : MonoBehaviour
{
    public GameObject trash;
    public GameManager gameManager;
    public DoorGrabController doorControl;

    void Start()
    {
        gameObject.SetActive(false);
    }

    private void Update()
    {
        gameManager.ChangeBudget(-Time.deltaTime*2);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == trash.GetComponent("CapsuleCollider"))
        {
            gameManager.CompletePuzzle("Ghost");
            if (doorControl)
            {
                doorControl.Unlock();
            }
            gameManager.ChangeBudget(50);
            gameManager.GhostStatus(false);
            Destroy(gameObject);
        }
    }
}
