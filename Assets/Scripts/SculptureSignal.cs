using UnityEngine;

public class SculptureSignal : MonoBehaviour
{
    public LookingSculpture looker;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnBecameVisible()
    {
        looker.Visibility(true);
    }

    private void OnBecameInvisible()
    {
        looker.Visibility(false);
    }
}
