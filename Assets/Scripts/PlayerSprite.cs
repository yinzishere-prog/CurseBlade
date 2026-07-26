using System;
using System.Collections;
using UnityEngine;

public class PlayerSprite : MonoBehaviour
{
    private const string DIRECTION_PARAMETER =
        "Direction";

    private const string IS_MOVING_PARAMETER =
        "IsMoving";

    private const string IS_ATTACKING_PARAMETER =
        "IsAttacking";

    private const string ATTACK_INDEX_PARAMETER =
        "AttackIndex";

    private const string IS_DASHING_PARAMETER =
        "IsDashing";    

    private const float FLASH_DURATION = 0.1f;

    private Animator animator;

    private SpriteRenderer spriteRenderer;

    private Player player;

    private PlayerSkills playerSkills;

    [SerializeField]
    private GameObject swordHitboxUp;

    [SerializeField]
    private GameObject swordHitboxDown;

    [SerializeField]
    private GameObject swordHitboxLeft;

    [SerializeField]
    private GameObject swordHitboxRight;

    private Player.FacingDirection
        currentDirection;

    private void Awake()
    {
        playerSkills =
            GetComponentInParent<PlayerSkills>();
        
        animator =
            GetComponent<Animator>();

        spriteRenderer =
            GetComponent<SpriteRenderer>();

        player =
            GetComponentInParent<Player>();

        DisableAllHitboxes();
    }

    private void Start()
    {
        if (player == null)
        {
            Debug.LogError(
                "Player reference missing!"
            );

            return;
        }

        player.DirectionChanged += OnDirectionChanged;

        player.MovementStarted += OnMovementStarted;

        player.MovementStopped += OnMovementStopped;

        player.AttackStarted += OnAttackStarted;

        player.AttackEnded += OnAttackEnded;

        player.Damaged += OnDamaged;

        if (playerSkills != null)
        {
            playerSkills.DashStarted += OnDashStarted;

            playerSkills.DashEnded += OnDashEnded;
        }

        player.SpecialAttackStarted += OnSpecialAttackStarted;
    }

    private void OnDestroy()
    {
        if (player == null)
            return;

        player.DirectionChanged -= OnDirectionChanged;

        player.MovementStarted -= OnMovementStarted;

        player.MovementStopped -= OnMovementStopped;

        player.AttackStarted -= OnAttackStarted;

        player.AttackEnded -= OnAttackEnded;

        player.Damaged -= OnDamaged;

        if (playerSkills != null)
        {
            playerSkills.DashStarted -= OnDashStarted;

            playerSkills.DashEnded -= OnDashEnded;
        }
    }

    private void OnDirectionChanged(object sender, Player.DirectionChangedEventArgs e)
    {
        currentDirection = e.FacingDirection;

        animator.SetFloat(DIRECTION_PARAMETER, (float)e.FacingDirection);

    }

    private void OnMovementStarted(object sender, EventArgs e)
    {
        animator.SetBool(IS_MOVING_PARAMETER, true);
    }

    private void OnMovementStopped(object sender, EventArgs e)
    {
        animator.SetBool(IS_MOVING_PARAMETER, false);
    }

    private void OnAttackStarted(object sender, Player.AttackEventArgs e)
    {
        animator.SetInteger(ATTACK_INDEX_PARAMETER, e.AttackIndex);

        animator.SetBool(IS_ATTACKING_PARAMETER, true);
    }

    private void OnAttackEnded(object sender, EventArgs e)
    {
        animator.SetBool(IS_ATTACKING_PARAMETER, false);

        DisableAllHitboxes();
    }

    private void OnDamaged(object sender, EventArgs e)
    {
        StartCoroutine(
            FlashCoroutine()
        );
    }

    private void OnDashStarted(object sender, EventArgs e)
    {
        animator.SetBool(IS_DASHING_PARAMETER, true);
    }

    private void OnDashEnded(object sender, EventArgs e)
    {
        animator.SetBool(IS_DASHING_PARAMETER, false);
    }

    private void OnSpecialAttackStarted(object sender, EventArgs e)
    {
        animator.SetTrigger("SlashAttack");
    }

    public void EnableHitbox()
    {
        DisableAllHitboxes();

        switch (currentDirection)
        {
            case Player.FacingDirection.Up:

                swordHitboxUp
                    .SetActive(true);

                break;

            case Player.FacingDirection.Down:

                swordHitboxDown
                    .SetActive(true);

                break;

            case Player.FacingDirection.Left:

                swordHitboxLeft
                    .SetActive(true);

                break;

            case Player.FacingDirection.Right:

                swordHitboxRight
                    .SetActive(true);

                break;
        }
    }

    public void DisableHitboxes()
    {
        DisableAllHitboxes();
    }

    public void EndAttack()
    {
        if (player == null)
            return;

        player.EndAttack();
    }

    private void DisableAllHitboxes()
    {
        if (swordHitboxUp != null)
        {
            swordHitboxUp
                .SetActive(false);
        }

        if (swordHitboxDown != null)
        {
            swordHitboxDown
                .SetActive(false);
        }

        if (swordHitboxLeft != null)
        {
            swordHitboxLeft
                .SetActive(false);
        }

        if (swordHitboxRight != null)
        {
            swordHitboxRight
                .SetActive(false);
        }
    }

    private IEnumerator FlashCoroutine()
    {
        spriteRenderer.color =
            Color.red;

        yield return
            new WaitForSeconds(
                FLASH_DURATION
            );

        spriteRenderer.color =
            Color.white;
    }

    public void ReleasePhoenixSlash()
    {
        GetComponentInParent<PlayerSpecialAttack>()
            .SpawnPhoenixSlash();
    }
}