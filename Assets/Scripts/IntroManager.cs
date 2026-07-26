using System.Collections;
using TMPro;
using UnityEngine;

public class IntroManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI storyText;

    private IEnumerator Start()
    {
        yield return ShowText("Every few years...", 2f);

        yield return ShowText("The Horrible Night returns.", 3f);

        yield return ShowText("Darkness spreads.", 2.5f);

        yield return ShowText("No one survives.", 2.5f);

        yield return ShowText("...", 1f);

        GameManager.Instance.ToAwakeningScene();
    }

    private IEnumerator ShowText(string message, float duration)
    {
        storyText.text = message;

        yield return new WaitForSeconds(duration);

        storyText.text = "";

        yield return new WaitForSeconds(0.5f);
    }
}