using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerParticles : MonoBehaviour
{
    [SerializeField]private GameObject afterImagePrefab;

    [SerializeField]private ParticleSystem dashDustParticleSystem;

    private SpriteRenderer spriteRenderer;

    private PlayerSkills playerSkills;

    private Player player;

    private float spawnTimer;

    private const float SPAWN_INTERVAL = 0.015f;

    private void Awake()
    {
        spriteRenderer =
            GetComponent<SpriteRenderer>();

        playerSkills = 
            GetComponentInParent<PlayerSkills>();    

        player = GetComponentInParent<Player>();
    }

    private void Start(){
        if (afterImagePrefab == null)
        {
            Debug.LogError("After Image Prefab is not assigned in the inspector.");
            return;
        }

        if (playerSkills == null)
        {
            Debug.LogError("PlayerSkills component not found in parent.");
            return;
        }

        playerSkills.DashStarted += OnDashStarted;
    }

    private void OnDestroy()
    {
        if (playerSkills != null)
        {
            playerSkills.DashStarted -= OnDashStarted;
        }
    }

    private void Update()
    {
        if (playerSkills.IsDashing())
        {
            spawnTimer += Time.deltaTime;

            if (spawnTimer >= SPAWN_INTERVAL)
            {
                CreateAfterImage();
                spawnTimer = 0f;
            }
        }
        else
        {
            spawnTimer = 0f;
        }
    }

    private void OnDashStarted(object sender, System.EventArgs e)
    {
        spawnTimer = 0f;

        Vector2 dashDirection = player.GetMovementInput();

        dashDustParticleSystem.transform.position = player.transform.position - (Vector3)(dashDirection.normalized * 0.2f);

        dashDustParticleSystem.Play();
    } 

    private void CreateAfterImage()
    {

        GameObject afterImage = Instantiate(afterImagePrefab, player.transform.position, player.transform.rotation);
        PlayerAfterImage afterImageScript = afterImage.GetComponent<PlayerAfterImage>();
        if (afterImageScript == null)
        {
            Debug.LogError("PlayerAfterImage component not found on after image prefab.");
            return;

        }

        Sprite currentSprite = spriteRenderer.sprite;
        afterImageScript.Initialize(currentSprite);
    }   
}
