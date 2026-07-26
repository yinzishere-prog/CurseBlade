using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RoomOneEnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int numberOfEnemiesToSpawn = 5;

    [Header("Tilemap Reference References")]
    [Tooltip("Drag your 'StoneFloor' Tilemap component here.")]
    [SerializeField] private Tilemap stoneFloorTilemap;

    [Header("Collision Layers to Avoid")]
    [Tooltip("Select the layers for WaterBody and DungeonBorder here.")]
    [SerializeField] private LayerMask obstacleLayers;
    
    [Tooltip("Keep this around 0.3 to 0.4 for accurate tile center checks.")]
    [SerializeField] private float safetyRadius = 0.35f;

    [Header("Room Completion Events")]
    [Tooltip("Drag the passage/door GameObject here that should ACTIVATE when all enemies die.")]
    [SerializeField] private GameObject passageToOpen;

    private List<GameObject> activeEnemies = new List<GameObject>();
    private bool hasSpawned = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasSpawned) return;

        if (collision.CompareTag("Player"))
        {
            if (stoneFloorTilemap == null)
            {
                Debug.LogError("RoomOneEnemySpawner: Please assign the StoneFloor Tilemap in the inspector!", this);
                return;
            }

            hasSpawned = true;
            SpawnEnemiesInRoom();
        }
    }

    private void SpawnEnemiesInRoom()
    {
        List<Vector3> validFloorPositions = new List<Vector3>();
        BoundsInt bounds = stoneFloorTilemap.cellBounds;

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (stoneFloorTilemap.HasTile(pos))
            {
                Vector3 worldPos = stoneFloorTilemap.GetCellCenterWorld(pos);
                validFloorPositions.Add(worldPos);
            }
        }

        int spawnedCount = 0;

        while (spawnedCount < numberOfEnemiesToSpawn && validFloorPositions.Count > 0)
        {
            int randomIndex = Random.Range(0, validFloorPositions.Count);
            Vector3 targetedPosition = validFloorPositions[randomIndex];

            Collider2D obstacleCheck = Physics2D.OverlapCircle(targetedPosition, safetyRadius, obstacleLayers);

            if (obstacleCheck == null)
            {
                GameObject spawnedEnemy = Instantiate(enemyPrefab, targetedPosition, Quaternion.identity);
                activeEnemies.Add(spawnedEnemy);
                
                spawnedCount++;
            }

            validFloorPositions.RemoveAt(randomIndex);
        }

        // Start tracking the list of living enemies now that spawning is complete
        StartCoroutine(TrackEnemyClearanceRoutine());
    }

    private IEnumerator TrackEnemyClearanceRoutine()
    {
        // Keep looping as long as there is at least one active enemy left alive
        while (activeEnemies.Count > 0)
        {
            // Filter out and remove any items from our list that have been destroyed
            activeEnemies.RemoveAll(enemy => enemy == null);

            // Yield frame context to keep performance smooth (checks once every 0.2 seconds)
            yield return new WaitForSeconds(0.2f);
        }

        Debug.Log("RoomOneEnemySpawner: All enemies cleared! Unlocking passage.");

        // Execute room completion workflow
        if (passageToOpen != null)
        {
            passageToOpen.SetActive(true); // Turn on the hidden passage/doorway layout
        }
        else
        {
            Debug.LogWarning("RoomOneEnemySpawner: No 'Passage To Open' object was assigned in the Inspector!", this);
        }

        // Clean shutdown: Deactivate this spawner object entirely so it stops processing physics
        gameObject.SetActive(false);
    }
}
