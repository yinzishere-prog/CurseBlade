using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScene : MonoBehaviour
{
    private const string STARTING_SCENE_NAME = "Intro";

    private void Update()
    {
        if (IsStartPressed())
        {
            StartTheGameAgain();
        }
    }

    private bool IsStartPressed()
    {
        return Input.GetKeyDown(KeyCode.Return)
               || Input.GetKeyDown(KeyCode.JoystickButton7);
    }

    private void StartTheGameAgain()
    {
        GameManager.Instance.LoadSceneWithTransition(STARTING_SCENE_NAME);
    }
}