using System.Collections;
using UnityEngine;

public class ToEnding : MonoBehaviour
{
    private bool hasTriggered;

    private void Update()
    {
        if (hasTriggered)
        {
            return;
        }

        // Find all enemies every frame
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        // If none exist → trigger ending
        if (enemies.Length == 0)
        {
            hasTriggered = true;

            // Optional small delay for NES feel
            StartCoroutine(LoadEnding());
        }
    }

    private IEnumerator LoadEnding()
    {
        yield return new WaitForSeconds(1f); // tiny victory pause

        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadSceneWithTransition("Ending");
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Ending");
        }
    }
}