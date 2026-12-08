using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;

public class TutorialDoorGrabController : MonoBehaviour
{
    public TutorialInstructions tutorialInstructions;
    public HandGrabInteractable handGrabInteractable;
    public ExitDoorAnimator doorAnimator;
    public AudioSource audioSource;
    public AudioClip doorSound;
    public GameManager gameManager;

    private bool opened = false;

    private void OnEnable()
    {
        if (handGrabInteractable != null)
            handGrabInteractable.WhenSelectingInteractorAdded.Action += OnGrabbed;
    }

    private void OnDisable()
    {
        if (handGrabInteractable != null)
            handGrabInteractable.WhenSelectingInteractorAdded.Action -= OnGrabbed;
    }

    private void OnGrabbed(HandGrabInteractor interactor)
    {
        if (opened)
            return;

        Debug.Log("Door grabbed!");

        if (tutorialInstructions.IsTutorialComplete())
        {
            opened = true;
            audioSource.PlayOneShot(doorSound);
            gameManager.ResetSeconds();
            doorAnimator.OpenDoors();
        }
        else
        {
            Debug.Log("The exit is locked! Complete the tutorial first.");
        }
    }
}