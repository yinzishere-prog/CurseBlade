using UnityEngine;
using TMPro;

public class InteractableTablet2 : MonoBehaviour
{
    [Header("Dialogue Settings")]
    [TextArea(2, 5)]
    [SerializeField] private string textToDisplay = "The Blade Demands a Price...";

    [Header("UI References")]
    [Tooltip("Drag your DialogueText TMP object here.")]
    [SerializeField] private TextMeshProUGUI dialogueTextComponent;

    private bool playerInZone = false;

    private void Update()
    {
        // If the player is in range and presses the NES Select key
        // (Default is LeftShift in Player.cs)
        if (playerInZone && Input.GetKeyDown(KeyCode.LeftShift))
        {
            ToggleDialogue();
        }
    }

    private void ToggleDialogue()
    {
        if (dialogueTextComponent == null) return;

        // If the box is empty, show the message. Otherwise, hide it.
        if (string.IsNullOrEmpty(dialogueTextComponent.text))
        {
            dialogueTextComponent.text = textToDisplay;
            Debug.Log("Tablet read: " + textToDisplay);
        }
        else
        {
            dialogueTextComponent.text = "";
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
            
            // Auto-hide the text if the player walks away
            if (dialogueTextComponent != null)
            {
                dialogueTextComponent.text = "";
            }
        }
    }
}