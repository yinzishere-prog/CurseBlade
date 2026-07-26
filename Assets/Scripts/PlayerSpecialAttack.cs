using UnityEngine;

public class PlayerSpecialAttack : MonoBehaviour
{
    [SerializeField] private GameObject phoenixSlashPrefab;

    private Player player;

    private const float SPECIAL_ATTACK_COOLDOWN = 10f;

    private bool canUseSpecialAttack = true;
    private float specialAttackCooldownTimer;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void Update()
    {
        UpdateSpecialAttackCooldown();
        HandleSpecialAttackInput();
    }

    private void HandleSpecialAttackInput()
    {
        if (!canUseSpecialAttack)
        {
            return;
        }

        bool keyboardInput =
            (Input.GetKey(KeyCode.Z) && Input.GetKeyDown(KeyCode.X)) ||
            (Input.GetKey(KeyCode.X) && Input.GetKeyDown(KeyCode.Z));

        bool controllerInput =
            (Input.GetButton("Fire1") && Input.GetButtonDown("Fire2")) ||
            (Input.GetButton("Fire2") && Input.GetButtonDown("Fire1"));

        if (keyboardInput || controllerInput)
        {
            SpawnPhoenixSlash();
        }
    }

    public bool CanFire()
    {
        return canUseSpecialAttack;
    }

    public void SpawnPhoenixSlash()
    {
        canUseSpecialAttack = false;
        specialAttackCooldownTimer = SPECIAL_ATTACK_COOLDOWN;

        Vector2 attackDirection = GetAttackDirection();

        Vector3 spawnPosition =
            transform.position +
            (Vector3)(attackDirection * 0.8f);

        GameObject phoenixSlash = Instantiate(
            phoenixSlashPrefab,
            spawnPosition,
            Quaternion.identity
        );

        PhoenixSlash phoenixSlashScript =
            phoenixSlash.GetComponent<PhoenixSlash>();

        phoenixSlashScript.Initialize(
            attackDirection,
            player.GetSwordAttackDamage() * 3,
            gameObject
        );
    }

    private Vector2 GetAttackDirection()
    {
        switch (player.GetFacingDirection())
        {
            case Player.FacingDirection.Up:
                return Vector2.up;

            case Player.FacingDirection.Down:
                return Vector2.down;

            case Player.FacingDirection.Left:
                return Vector2.left;

            default:
                return Vector2.right;
        }
    }

    private void UpdateSpecialAttackCooldown()
    {
        if (canUseSpecialAttack)
        {
            return;
        }

        specialAttackCooldownTimer -= Time.deltaTime;

        if (specialAttackCooldownTimer <= 0f)
        {
            canUseSpecialAttack = true;
        }
    }
}