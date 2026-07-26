using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndingManager : MonoBehaviour
{
    private const float FADE_DURATION = 1f;

    [SerializeField] private TextMeshProUGUI storyText;
    [SerializeField] private GameObject sword;
    [SerializeField] private Image fadeImage;

    private IEnumerator Start()
    {
        sword.SetActive(false);

        yield return FadeIn();

        yield return ShowText("The storm had ended.", 3f);

        yield return ShowText("The world grew silent.", 3f);

        yield return ShowText("The Horrible Night was over.", 3f);

        yield return ShowText("...", 2f);

        yield return ShowText("But curses do not die.", 3f);

        yield return ShowText("They only wait.", 3f);

        storyText.text = "";

        sword.SetActive(true);

        yield return new WaitForSeconds(2f);

        yield return ShowText("CURSEBLADE", 3f);

        yield return ShowText("THE END", 3f);

        yield return FadeOut();

        SceneManager.LoadScene("Credits");
    }

    private IEnumerator ShowText(string message, float duration)
    {
        storyText.text = message;

        yield return new WaitForSeconds(duration);

        storyText.text = "";

        yield return new WaitForSeconds(0.5f);
    }

    private IEnumerator FadeIn()
    {
        Color color = fadeImage.color;

        float elapsedTime = 0f;

        while (elapsedTime < FADE_DURATION)
        {
            elapsedTime += Time.deltaTime;

            color.a = Mathf.Lerp(1f, 0f, elapsedTime / FADE_DURATION);

            fadeImage.color = color;

            yield return null;
        }

        color.a = 0f;

        fadeImage.color = color;
    }

    private IEnumerator FadeOut()
    {
        Color color = fadeImage.color;

        float elapsedTime = 0f;

        while (elapsedTime < FADE_DURATION)
        {
            elapsedTime += Time.deltaTime;

            color.a = Mathf.Lerp(0f, 1f, elapsedTime / FADE_DURATION);

            fadeImage.color = color;

            yield return null;
        }

        color.a = 1f;

        fadeImage.color = color;
    }
}