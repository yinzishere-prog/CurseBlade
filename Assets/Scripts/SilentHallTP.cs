using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SilentHallTP : MonoBehaviour
{
    private Collider2D tpCollider;

    private void Awake()
    {
        tpCollider = GetComponent<Collider2D>();

        tpCollider.enabled = false; // Start with the teleport disabled until the player defeats all enemies
    }

    private void Update(){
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

        // If no active enemies are found, enable the teleport collider
        if (activeEnemyCount == 0)
        {
            tpCollider.enabled = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.ToSilentHall(); // Load the next scene when the player enters the teleport area
        }
    }
}
