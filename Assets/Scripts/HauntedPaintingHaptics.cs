
using UnityEngine;
using System.Collections;

public class HauntedPaintingHaptics : MonoBehaviour
{
    public float vibrationDuration = 0.3f;
    public float vibrationStrength = 0.6f;

    public void PlayHaptics()
    {
        StartCoroutine(VibrateControllers());
    }

    private IEnumerator VibrateControllers()
    {
        OVRInput.SetControllerVibration(
            1f,
            vibrationStrength,
            OVRInput.Controller.LTouch | OVRInput.Controller.RTouch
        );

        yield return new WaitForSeconds(vibrationDuration);

        OVRInput.SetControllerVibration(
            0f,
            0f,
            OVRInput.Controller.LTouch | OVRInput.Controller.RTouch
        );
    }
}
