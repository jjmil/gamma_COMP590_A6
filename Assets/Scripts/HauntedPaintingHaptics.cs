
using UnityEngine;
using System.Collections;

public class HauntedPaintingHaptics : MonoBehaviour
{
    public float vibrationStrength = 1.0f;
    public float refreshInterval = 1.0f;

    private Coroutine vibrationRoutine;

    private OVRInput.Controller controllers =
        OVRInput.Controller.LTouch | OVRInput.Controller.RTouch;

    public void StartHaptics()
    {
        if (vibrationRoutine != null)
        {
            StopCoroutine(vibrationRoutine);
        }

        vibrationRoutine = StartCoroutine(KeepVibrating());
    }

    private IEnumerator KeepVibrating()
    {
        while (true)
        {
            OVRInput.SetControllerVibration(
                1f,
                vibrationStrength,
                controllers
            );

            yield return new WaitForSeconds(refreshInterval);
        }
    }

    public void StopHaptics()
    {
        if (vibrationRoutine != null)
        {
            StopCoroutine(vibrationRoutine);
            vibrationRoutine = null;
        }

        OVRInput.SetControllerVibration(0f, 0f, controllers);
    }

    private void OnDisable()
    {
        StopHaptics();
    }
}
