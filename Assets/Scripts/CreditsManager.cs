using UnityEngine;
using TMPro; // Since you are using TextMeshPro
using UnityEngine.SceneManagement; // If you want to load a menu afterward

public class CreditsManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private RectTransform creditsContainer; // The parent Panel or CreditsText object
    [SerializeField] private GameObject continueText;       // Your 'ContinueText' object

    [Header("Settings")]
    [SerializeField] private float scrollSpeed = 50f;       // Speed of the text crawl
    [SerializeField] private float endYPosition = 800f;     // The Y coordinate where scrolling stops

    private bool isFinished = false;

    void Update()
    {
        // 1. Roll the credits upward
        if (!isFinished)
        {
            creditsContainer.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;

            // Check if the credits have scrolled past the end point
            if (creditsContainer.anchoredPosition.y >= endYPosition)
            {
                OnCreditsFinished();
            }
        }

        // 2. Handle key press to skip or go back to main menu
        if (Input.anyKeyDown)
        {
            GameManager.Instance.LoadSceneWithTransition("MainMenu");
        }
    }

    void OnCreditsFinished()
    {
        isFinished = true;
        
        // Activate the "Press Any Key" prompt if you want it to appear at the end
        if (continueText != null)
        {
            continueText.SetActive(true);
        }
    }
}