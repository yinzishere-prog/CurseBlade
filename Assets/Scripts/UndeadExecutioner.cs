using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class UndeadExecutioner : MonoBehaviour, IDamageable
{
    private enum BossState
    {
        Chasing,
        Attacking,
        PhaseTransition,
        Dead
    }

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float phaseTwoMoveSpeed = 3f;

    [Header("Combat")]
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float phaseTwoAttackCooldown = 1.2f;

    [SerializeField] private int attackDamage = 4;
    [SerializeField] private int heavyCleaveDamage = 8;

    [Header("Health")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float phaseTwoThreshold = 0.5f;

    [Header("Knockback Scaling")]
    [SerializeField] private float lightKnockbackMultiplier = 0.8f;
    [SerializeField] private float heavyKnockbackMultiplier = 1.6f;
    [SerializeField] private float baseKnockbackForce = 6f;
    [SerializeField] private float maxKnockback = 6.5f;

    [Header("Camera Shake")]
    [SerializeField] private float heavyCleaveShakeDuration = 0.2f;
    [SerializeField] private float heavyCleaveShakeMagnitude = 0.15f;

    [Header("Hit Feedback Shake")]
    [SerializeField] private float hitShakeDuration = 0.1f;
    [SerializeField] private float hitShakeMagnitude = 0.1f;

    [Header("Audio")]
    [SerializeField] private AudioClip deathClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip takeDamageClip;
    [SerializeField] private AudioClip heavyCleaveClip;

    private Rigidbody2D rb2d;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;

    private Transform playerTransform;
    private Transform cameraTransform;

    private BossState currentState;

    private Coroutine damageFlashCoroutine;

    private int currentHealth;

    private bool isPhaseTwoActive;
    private bool isInvincible;

    private float attackTimer;

    private Vector3 cameraOriginalPosition;

    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        cameraTransform = Camera.main.transform;
    }

    private void Start()
    {
        currentHealth = maxHealth;

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }

        currentState = BossState.Chasing;
    }

    private void Update()
    {
        if (currentState == BossState.Dead || playerTransform == null)
        {
            return;
        }

        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }

        UpdateFacingDirection();

        if (currentState == BossState.Chasing)
        {
            HandleChaseState();
        }
    }

    private void FixedUpdate()
    {
        if (currentState != BossState.Chasing)
        {
            return;
        }

        Vector2 direction =
            (playerTransform.position - transform.position).normalized;

        float currentMoveSpeed =
            isPhaseTwoActive
                ? phaseTwoMoveSpeed
                : moveSpeed;

        rb2d.MovePosition(
            rb2d.position +
            direction * currentMoveSpeed * Time.fixedDeltaTime);
    }

    private void HandleChaseState()
    {
        float distanceToPlayer =
            Vector2.Distance(transform.position, playerTransform.position);

        animator.SetBool("IsMoving", true);

        if (distanceToPlayer <= attackRange &&
            attackTimer <= 0f)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        currentState = BossState.Attacking;

        rb2d.velocity = Vector2.zero;
        animator.SetBool("IsMoving", false);

        bool useHeavyCleave =
            isPhaseTwoActive &&
            Random.value < 0.35f;

        if (useHeavyCleave)
        {
            animator.SetTrigger("HeavyCleave");

            yield return StartCoroutine(AttackWarningFlash());

            yield return new WaitForSeconds(0.45f);

            StartCoroutine(HeavyCleaveScreenShake());

            DamagePlayer(heavyCleaveDamage);
            audioSource.clip = heavyCleaveClip;
            audioSource.Play();
        }
        else
        {
            animator.SetTrigger("Attack");

            yield return StartCoroutine(AttackWarningFlash());

            yield return new WaitForSeconds(0.25f);

            DamagePlayer(attackDamage);
        }

        attackTimer =
            isPhaseTwoActive
                ? phaseTwoAttackCooldown
                : attackCooldown;

        currentState = BossState.Chasing;
    }

    private IEnumerator AttackWarningFlash()
    {
        if (spriteRenderer == null)
        {
            yield break;
        }

        spriteRenderer.color = new Color(1f, 1f, 0.3f);
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.color = Color.white;
    }

    private IEnumerator HeavyCleaveScreenShake()
    {
        if (cameraTransform == null)
        {
            yield break;
        }

        cameraOriginalPosition = cameraTransform.position;

        float elapsed = 0f;

        while (elapsed < heavyCleaveShakeDuration)
        {
            float xOffset = Random.Range(-1f, 1f) * heavyCleaveShakeMagnitude;
            float yOffset = Random.Range(-1f, 1f) * heavyCleaveShakeMagnitude;

            cameraTransform.position =
                cameraOriginalPosition + new Vector3(xOffset, yOffset, 0f);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        cameraTransform.position = cameraOriginalPosition;
    }

    private IEnumerator HitScreenShake()
    {
        if (cameraTransform == null)
        {
            yield break;
        }

        cameraOriginalPosition = cameraTransform.position;

        float elapsed = 0f;

        while (elapsed < hitShakeDuration)
        {
            float xOffset = Random.Range(-1f, 1f) * hitShakeMagnitude;
            float yOffset = Random.Range(-1f, 1f) * hitShakeMagnitude;

            cameraTransform.position =
                cameraOriginalPosition + new Vector3(xOffset, yOffset, 0f);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        cameraTransform.position = cameraOriginalPosition;
    }

    private void DamagePlayer(int damage)
    {
        if (playerTransform == null)
        {
            return;
        }

        Player player =
            playerTransform.GetComponent<Player>();

        if (player == null)
        {
            return;
        }

        float distanceToPlayer =
            Vector2.Distance(transform.position, playerTransform.position);

        float hitRange =
            isPhaseTwoActive
                ? attackRange + 0.5f
                : attackRange;

        if (distanceToPlayer > hitRange)
        {
            return;
        }

        Vector2 knockbackDirection =
            (playerTransform.position - transform.position).normalized;

        // 🧱 basic wall safety bias
        RaycastHit2D hit =
            Physics2D.Raycast(playerTransform.position, knockbackDirection, 0.5f);

        if (hit.collider != null)
        {
            knockbackDirection =
                (knockbackDirection + Vector2.up * 0.5f).normalized;
        }

        float knockbackMultiplier =
            damage >= heavyCleaveDamage
                ? heavyKnockbackMultiplier
                : lightKnockbackMultiplier;

        Vector2 finalKnockback =
            knockbackDirection * baseKnockbackForce * knockbackMultiplier;

        // 🛑 HARD LIMIT
        if (finalKnockback.magnitude > maxKnockback)
        {
            finalKnockback =
                finalKnockback.normalized * maxKnockback;
        }

        player.SetDamageDirection(finalKnockback);
        player.TakeDamage(damage);

        StartCoroutine(HitScreenShake());

        audioSource.clip = hitClip;
        audioSource.Play();
    }

    private void UpdateFacingDirection()
    {
        Vector3 scale = transform.localScale;

        scale.x =
            playerTransform.position.x < transform.position.x
                ? -1f
                : 1f;

        transform.localScale = scale;
    }

    public void TakeDamage(int damage)
    {
        if (currentState == BossState.Dead || isInvincible)
        {
            return;
        }

        currentHealth -= damage;

        if (damageFlashCoroutine != null)
        {
            StopCoroutine(damageFlashCoroutine);
        }

        damageFlashCoroutine = StartCoroutine(DamageFlashRoutine());

        if (!isPhaseTwoActive &&
            currentHealth <= maxHealth * phaseTwoThreshold &&
            currentHealth > 0)
        {
            StartCoroutine(PhaseTwoRoutine());
            return;
        }

        if (currentHealth <= 0)
        {
            Die();
        }

        StartCoroutine(HitPauseRoutine());

        audioSource.clip = takeDamageClip;
        audioSource.Play();
    }

    private IEnumerator PhaseTwoRoutine()
    {
        currentState = BossState.PhaseTransition;

        isInvincible = true;

        animator.SetBool("IsMoving", false);
        animator.SetTrigger("Roar");

        yield return new WaitForSeconds(1.5f);

        isPhaseTwoActive = true;
        isInvincible = false;

        currentState = BossState.Chasing;
    }

    private IEnumerator DamageFlashRoutine()
    {
        if (spriteRenderer == null)
        {
            yield break;
        }

        spriteRenderer.color = new Color(1f, 0.2f, 0.2f);
        yield return new WaitForSeconds(0.05f);

        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.05f);

        spriteRenderer.color = new Color(1f, 0.2f, 0.2f);
        yield return new WaitForSeconds(0.05f);

        spriteRenderer.color = Color.white;
    }

    private void Die()
    {
        currentState = BossState.Dead;

        rb2d.velocity = Vector2.zero;
        animator.SetTrigger("Die");

        Collider2D collider =
            GetComponent<Collider2D>();

        if (collider != null)
        {
            collider.enabled = false;
        }

        StartCoroutine(DeathRoutine());

        audioSource.clip = deathClip;
        audioSource.Play();
    }

    private IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }

    private IEnumerator HitPauseRoutine()
    {
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(0.06f);
        Time.timeScale = 1f;
    }
}