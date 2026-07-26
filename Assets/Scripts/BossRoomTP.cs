using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossRoomTP : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.ToBossRoom(); // Load the boss room scene when the player enters the teleport area
        }
    }
}
