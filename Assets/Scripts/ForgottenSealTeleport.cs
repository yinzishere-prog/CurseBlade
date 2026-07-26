using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ForgottenSealTeleport : MonoBehaviour
{
    [SerializeField]private GameObject closedDoorWay; // Reference to the closed doorway GameObject
    [SerializeField]private GameObject openDoorWay; // Reference to the open doorway GameObject

    private Collider2D doorWayCollider;

    private void Awake(){
        doorWayCollider = GetComponent<Collider2D>();

        closedDoorWay.SetActive(true); // Ensure the closed doorway is visible at the start
        openDoorWay.SetActive(false); // Ensure the open doorway is hidden at the start
    }

    private void Update()
    {
        CheckRemainingEnemies();
    }
    
    private void CheckRemainingEnemies()
    {
        // Find all objects in the current scene with the "Enemy" tag
        GameObject[] remainingEnemies = GameObject.FindGameObjectsWithTag("Enemy");

        // Filter out any references that are null, destroyed, or inactive
        int activeEnemyCount = 0;
        foreach (GameObject enemy in remainingEnemies)
        {
            if (enemy != null && enemy.activeInHierarchy)
            {
                activeEnemyCount++;
            }
        }

        // If no active enemies are found, trigger the door open sequence
        if (activeEnemyCount == 0)
        {
            OpenDoorWay();
        }
    }

    private void OpenDoorWay()
    {
        doorWayCollider.enabled = true; // Enable the collider to allow passage

        closedDoorWay.SetActive(false); // Hide the closed doorway
        openDoorWay.SetActive(true); // Show the open doorway
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.ToForgottenSeal(); // Load the next scene when the player enters the doorway
        }
    }
}
