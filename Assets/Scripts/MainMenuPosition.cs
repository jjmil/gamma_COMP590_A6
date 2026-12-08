
using UnityEngine;

public class MainMenuPosition : MonoBehaviour
{
    public Transform playerCamera;
    public float distance = 2f;
    public float heightOffset = 0.4f;

    void Start()
    {
        if (playerCamera == null)
        {
            Debug.LogError("Player camera is not assigned!");
            return;
        }

        Vector3 forward = playerCamera.forward;
        forward.y = 0;
        forward.Normalize();

        transform.position = playerCamera.position
            + forward * distance
            + Vector3.up * heightOffset;

        transform.rotation = Quaternion.LookRotation(forward);
    }
}
