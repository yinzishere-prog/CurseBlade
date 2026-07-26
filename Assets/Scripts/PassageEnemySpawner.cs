using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PassageEnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int numberOfEnemiesToSpawn = 2;
    [Tooltip("Minimum distance in units the enemy must be from the player to spawn.")]
    [SerializeField] private float minDistanceFromPlayer = 4.0f;

    [Header("Tilemap References")]
    [Tooltip("Drag the tilemap representing the passage floor here.")]
    [SerializeField] private Tilemap passageFloorTilemap;

    [Header("Collision Layers to Avoid")]
    [Tooltip("Select the layers for WaterBody and DungeonBorder here.")]
    [SerializeField] private LayerMask obstacleLayers;
    [SerializeField] private float safetyRadius = 0.35f;

    private List<GameObject> activeEnemies = new List<GameObject>();
    private bool hasSpawned = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasSpawned) return;

        if (collision.CompareTag("Player"))
        {
            if (passageFloorTilemap == null)
            {
                Debug.LogError("PassageEnemySpawner: Please assign the Passage Floor Tilemap in the inspector!", this);
                return;
            }

            hasSpawned = true;
            SpawnEnemiesInPassage(collision.transform.position);
        }
    }

    private void SpawnEnemiesInPassage(Vector3 playerPosition)
    {
        List<Vector3> validFloorPositions = new List<Vector3>();
        BoundsInt bounds = passageFloorTilemap.cellBounds;

        // 1. Gather all potential positions on the passage tilemap
        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (passageFloorTilemap.HasTile(pos))
            {
                Vector3 worldPos = passageFloorTilemap.GetCellCenterWorld(pos);
                
                // 2. Check if the tile is far enough away from the player's entry position
                if (Vector3.Distance(worldPos, playerPosition) >= minDistanceFromPlayer)
                {
                    validFloorPositions.Add(worldPos);
                }
            }
        }

        // 3. Spawn the specified number of enemies from the filtered list
        int spawnedCount = 0;

        while (spawnedCount < numberOfEnemiesToSpawn && validFloorPositions.Count > 0)
        {
            int randomIndex = Random.Range(0, validFloorPositions.Count);
            Vector3 targetedPosition = validFloorPositions[randomIndex];

            // 4. Double-check that it does not overlap with any borders or hazards
            Collider2D obstacleCheck = Physics2D.OverlapCircle(targetedPosition, safetyRadius, obstacleLayers);

            if (obstacleCheck == null)
            {
                GameObject spawnedEnemy = Instantiate(enemyPrefab, targetedPosition, Quaternion.identity);
                activeEnemies.Add(spawnedEnemy);
                
                spawnedCount++;
            }

            validFloorPositions.RemoveAt(randomIndex);
        }

        if (spawnedCount < numberOfEnemiesToSpawn)
        {
            Debug.LogWarning($"PassageEnemySpawner: Only spawned {spawnedCount}/{numberOfEnemiesToSpawn} enemies. Increase your passage tilemap size or lower minDistanceFromPlayer.");
        }
    }
}
