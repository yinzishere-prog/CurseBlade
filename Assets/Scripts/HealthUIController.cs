using System;
using UnityEngine;
using TMPro; // Required for TextMesh Pro

public class HealthUIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Player player;
    [SerializeField] private TextMeshProUGUI healthText;

    private void Start()
    {
        if (player != null)
        {
            // Subscribe to the health change event
            player.HealthChanged += OnHealthChanged;
            
            // Force an initial update if the text hasn't registered yet
            UpdateHealthDisplay(player.GetSwordAttackDamage() == 6 ? 20 : 20); // Fallback init
        }
        else
        {
            Debug.LogError("Player reference missing on HealthUIController!", this);
        }
    }

    private void OnDestroy()
    {
        if (player != null)
        {
            // Unsubscribe to avoid memory leaks
            player.HealthChanged -= OnHealthChanged;
        }
    }

    private void OnHealthChanged(object sender, int currentHealth)
    {
        UpdateHealthDisplay(currentHealth);
    }

    private void UpdateHealthDisplay(int currentHealth)
    {
        if (healthText != null)
        {
            // Formats the text to match your NES retro style: "20 OUT OF 20"
            healthText.text = $"{currentHealth} OUT OF \n     20";
        }
    }
}