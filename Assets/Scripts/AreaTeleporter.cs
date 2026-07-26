using UnityEngine;

public class AreaTeleporter : MonoBehaviour
{
    [Header("Teleport Settings")]
    [Tooltip("Drag the Transform or GameObject destination marker where the player should land.")]
    [SerializeField] private Transform teleportDestination;

    // Cache reference to our own collider so we can disable it
    private BoxCollider2D triggerCollider;

    private void Awake()
    {
        // Automatically fetch the BoxCollider2D attached to this specific object
        triggerCollider = GetComponent<BoxCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verify that the object entering the zone is the Player
        if (collision.CompareTag("Player"))
        {
            if (teleportDestination == null)
            {
                Debug.LogError("AreaTeleporter: Please assign a Teleport Destination in the Inspector!", this);
                return;
            }

            // 1. Move the player instantly to the new location coordinates
            collision.transform.position = teleportDestination.position;

            // Add this line only if you experience camera snapping/lag issues during teleport:
            //Cinemachine.CinemachineCore.Instance.ForceCameraPosition(teleportDestination.position, Quaternion.identity);


            // 2. Disable this collider component immediately to prevent re-triggering
            if (triggerCollider != null)
            {
                triggerCollider.enabled = false;
                Debug.Log($"AreaTeleporter: Player teleported to {teleportDestination.name}. Trigger deactivated!");
            }
        }
    }
}
