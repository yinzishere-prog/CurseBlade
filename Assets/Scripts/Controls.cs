using UnityEngine;
using UnityEngine.SceneManagement;

public class Controls : MonoBehaviour
{
    private const string MAIN_MENU_SCENE_NAME = "MainMenu";

    private void Update()
    {
        if (IsStartPressed())
        {
            ReturnToMainMenu();
        }
    }

    private bool IsStartPressed()
    {
        return Input.GetKeyDown(KeyCode.Return)
               || Input.GetKeyDown(KeyCode.JoystickButton7);
    }

    private void ReturnToMainMenu()
    {
        GameManager.Instance.LoadSceneWithTransition(MAIN_MENU_SCENE_NAME);
    }
}