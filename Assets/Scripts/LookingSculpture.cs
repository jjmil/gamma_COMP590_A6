using UnityEngine;

public class LookingSculpture : MonoBehaviour
{
    public Transform player;

    private bool follow = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (player)
        {
            transform.LookAt(player);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (follow)
        {
            transform.LookAt(Camera.main.transform.position, -Vector3.up);
        }
    }

    public void Visibility(bool visible)
    {
        follow = !visible;
    }
}
