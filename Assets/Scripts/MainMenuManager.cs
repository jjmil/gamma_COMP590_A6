
using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenu;

    public void StartGame()
    {
        mainMenu.SetActive(false);
    }
}
