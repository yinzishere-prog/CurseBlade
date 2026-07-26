using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour, IDamageable
{
    // ---------------- CONSTANTS ----------------

    private const float DEFAULT_MOVE_SPEED = 5f;
    private const int FIRST_ATTACK_INDEX = 0;
    private const int SECOND_ATTACK_INDEX = 1;
    private const float COMBO_RESET_DURATION = 0.6f;

    private const float KNOCKBACK_FORCE = 6f;
    private const float KNOCKBACK_DURATION = 0.2f;
    private const float HIT_PAUSE_DURATION = 0.1f;
    private const float DAMAGE_COOLDOWN_DURATION = 0.5f;
    private const int DEFAULT_MAX_HEALTH = 20;

    // ---------------- INPUT ----------------

    [Header("NES Keybinds (Keyboard)")]
    [SerializeField] private KeyCode nesAButtonKey = KeyCode.Z;
    [SerializeField] private KeyCode nesBButtonKey = KeyCode.X;
    [SerializeField] private KeyCode nesStartKey = KeyCode.Return;
    [SerializeField] private KeyCode nesSelectKey = KeyCode.LeftShift;

    // ---------------- PLAYER SETTINGS ----------------

    [Header("Player Settings")]
    [SerializeField] private float moveSpeed = DEFAULT_MOVE_SPEED;
    [SerializeField] private int maxHealth = DEFAULT_MAX_HEALTH;
    [SerializeField] private int swordAttackDamage = 6;
    [SerializeField] private int currentHealth;

    // ---------------- REGEN ----------------

    [Header("Health Regeneration Settings")]
    [SerializeField] private float regenDelay = 5.0f;
    [SerializeField] private float regenInterval = 1.5f;

    private float regenDelayTimer;
    private float regenTickTimer;

    //-----------------PlayerSFX----------------
    [SerializeField]private AudioClip swordAttackClip;
    [SerializeField]private AudioClip hitClip;

    // ---------------- COMPONENTS ----------------

    private Rigidbody2D rigidbody2DComponent;
    private PlayerSkills playerSkills;
    private PlayerSpecialAttack specialAttackScript;
    private AudioSource audioSource;

    // ---------------- MOVEMENT / STATE ----------------

    private Vector2 movementInput;
    private Vector2 lastDamageSourceDirection;

    private bool isAttacking;
    private bool isInvincible;
    private bool wasMovingLastFrame;
    private bool isUsingSpecialAttack;

    private float knockbackTimer;
    private float damageCooldownTimer;
    private float comboResetTimer;

    private int currentAttackIndex;
    private FacingDirection facingDirection;

    // ---------------- ENUM ----------------

    public enum FacingDirection { Up = 0, Down = 1, Left = 2, Right = 3 }

    // ---------------- EVENTS ----------------

    public class DirectionChangedEventArgs : EventArgs
    {
        public FacingDirection FacingDirection { get; }
        public DirectionChangedEventArgs(FacingDirection facingDirection)
            => FacingDirection = facingDirection;
    }

    public class AttackEventArgs : EventArgs
    {
        public int AttackIndex { get; }
        public AttackEventArgs(int attackIndex)
            => AttackIndex = attackIndex;
    }

    public event EventHandler<DirectionChangedEventArgs> DirectionChanged;
    public event EventHandler<EventArgs> MovementStarted;
    public event EventHandler<EventArgs> MovementStopped;
    public event EventHandler<AttackEventArgs> AttackStarted;
    public event EventHandler<EventArgs> AttackEnded;
    public event EventHandler<EventArgs> Damaged;
    public event EventHandler<EventArgs> Died;
    public event EventHandler<EventArgs> SpecialAttackStarted;
    public event EventHandler<int> HealthChanged;

    // ---------------- UNITY LIFECYCLE ----------------

    private void Awake()
    {
        rigidbody2DComponent = GetComponent<Rigidbody2D>();
        playerSkills = GetComponent<PlayerSkills>();
        specialAttackScript = GetComponent<PlayerSpecialAttack>();
        audioSource = GetComponent<AudioSource>();

        currentAttackIndex = FIRST_ATTACK_INDEX;
    }

    private void Start()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.savedCurrentHealth != -1)
        {
            maxHealth = GameManager.Instance.savedMaxHealth;
            currentHealth = GameManager.Instance.savedCurrentHealth;
        }
        else
        {
            currentHealth = maxHealth;
        }

        HealthChanged?.Invoke(this, currentHealth);
    }

    private void Update()
    {
        ReadInput();
        HandleNESInput();
        UpdateFacingDirection();
        UpdateMovementState();
        UpdateDamageCooldown();
        UpdateComboTimer();
        UpdateHealthRegeneration();
    }

    private void FixedUpdate()
    {
        HandleKnockbackTimer();
        ApplyMovement();
    }

    // ---------------- INPUT ----------------

    private void ReadInput()
    {
        if (isAttacking || knockbackTimer > 0f ||
            (playerSkills != null && playerSkills.IsDashing()))
        {
            movementInput = Vector2.zero;
            return;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        movementInput = new Vector2(horizontal, vertical);

        if (movementInput.magnitude > 0)
            movementInput = movementInput.normalized;
    }

    private void HandleNESInput()
    {
        if ((Input.GetKeyDown(nesAButtonKey) || Input.GetButtonDown("Fire1"))
            && !isAttacking)
        {
            StartAttack();
        }
    }

    // ---------------- MOVEMENT ----------------

    private void ApplyMovement()
    {
        if (knockbackTimer > 0f ||
            (playerSkills != null && playerSkills.IsDashing()))
            return;

        rigidbody2DComponent.velocity = movementInput * moveSpeed;
    }

    private void HandleKnockbackTimer()
    {
        if (knockbackTimer <= 0f) return;

        knockbackTimer -= Time.fixedDeltaTime;

        if (knockbackTimer <= 0f)
            rigidbody2DComponent.velocity = Vector2.zero;
    }

    // ---------------- ATTACK ----------------

    private void StartAttack()
    {
        isAttacking = true;
        rigidbody2DComponent.velocity = Vector2.zero;

        AttackStarted?.Invoke(this, new AttackEventArgs(currentAttackIndex));

        comboResetTimer = COMBO_RESET_DURATION;
        currentAttackIndex++;

        if (currentAttackIndex > SECOND_ATTACK_INDEX)
            currentAttackIndex = FIRST_ATTACK_INDEX;

        audioSource.clip = swordAttackClip;
        audioSource.Play();    
    }
    
    public void EndAttack()
    {
        isAttacking = false;
        AttackEnded?.Invoke(this, EventArgs.Empty);
    }

    private void UpdateComboTimer()
    {
        if (comboResetTimer <= 0f) return;

        comboResetTimer -= Time.deltaTime;

        if (comboResetTimer <= 0f)
            currentAttackIndex = FIRST_ATTACK_INDEX;
    }

    // ---------------- DAMAGE ----------------

    public void TakeDamage(int damage)
    {
        if ((playerSkills != null && playerSkills.IsDashing())
            || isInvincible)
            return;

        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        HealthChanged?.Invoke(this, currentHealth);

        ApplyKnockback();
        Damaged?.Invoke(this, EventArgs.Empty);

        regenDelayTimer = regenDelay;
        regenTickTimer = 0f;

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        isInvincible = true;
        damageCooldownTimer = DAMAGE_COOLDOWN_DURATION;

        StartCoroutine(HitPauseCoroutine());

        audioSource.clip = hitClip;
        audioSource.Play();
    }

    private void ApplyKnockback()
    {
        Vector2 direction =
            lastDamageSourceDirection == Vector2.zero
                ? Vector2.down
                : lastDamageSourceDirection;

        Vector2 knockbackVector =
            direction.normalized * KNOCKBACK_FORCE * 0.1f;

        Vector2 targetPosition =
            rigidbody2DComponent.position + knockbackVector;

        // Check if destination is blocked
        RaycastHit2D hit = Physics2D.Raycast(
            rigidbody2DComponent.position,
            direction,
            KNOCKBACK_FORCE * 0.1f
        );

        if (hit.collider == null)
        {
            rigidbody2DComponent.MovePosition(targetPosition);
        }
        else
        {
            // stop just before wall
            rigidbody2DComponent.MovePosition(hit.point - direction * 0.05f);
        }

        knockbackTimer = KNOCKBACK_DURATION;
    }

    private IEnumerator HitPauseCoroutine()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(HIT_PAUSE_DURATION);
        Time.timeScale = 1f;
    }

    private void UpdateDamageCooldown()
    {
        if (!isInvincible) return;

        damageCooldownTimer -= Time.deltaTime;

        if (damageCooldownTimer <= 0f)
            isInvincible = false;
    }

    private void Die()
    {
        if (Died != null)
            Died.Invoke(this, EventArgs.Empty);

        // Freeze player input immediately
        movementInput = Vector2.zero;
        isAttacking = false;

        // Stop physics cleanly
        rigidbody2DComponent.velocity = Vector2.zero;
        rigidbody2DComponent.simulated = false;

        // Optional: disable collider so no more hits happen
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // Call scene transition safely AFTER cleanup
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        // tiny delay so animations / hit pause / effects can finish
        yield return new WaitForSecondsRealtime(0.05f);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ToDeathScene();
        }
    }

    // ---------------- REGEN ----------------

    private void UpdateHealthRegeneration()
    {
        if (currentHealth >= maxHealth || currentHealth <= 0)
            return;

        if (regenDelayTimer > 0f)
        {
            regenDelayTimer -= Time.deltaTime;
            return;
        }

        regenTickTimer += Time.deltaTime;

        if (regenTickTimer >= regenInterval)
        {
            regenTickTimer = 0f;

            currentHealth++;

            if (currentHealth > maxHealth)
                currentHealth = maxHealth;

            HealthChanged?.Invoke(this, currentHealth);
        }
    }

    // ---------------- FACING ----------------

    private void UpdateFacingDirection()
    {
        if (movementInput == Vector2.zero) return;

        FacingDirection previousDirection = facingDirection;

        if (Mathf.Abs(movementInput.x) > Mathf.Abs(movementInput.y))
            facingDirection = movementInput.x > 0f
                ? FacingDirection.Right
                : FacingDirection.Left;
        else
            facingDirection = movementInput.y > 0f
                ? FacingDirection.Up
                : FacingDirection.Down;

        if (previousDirection != facingDirection)
            DirectionChanged?.Invoke(
                this,
                new DirectionChangedEventArgs(facingDirection));
    }

    public void SetFacingDirection(Vector2 direction)
    {
        if (direction == Vector2.zero) return;

        FacingDirection previousDirection = facingDirection;

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            facingDirection = direction.x > 0f
                ? FacingDirection.Right
                : FacingDirection.Left;
        else
            facingDirection = direction.y > 0f
                ? FacingDirection.Up
                : FacingDirection.Down;

        if (previousDirection != facingDirection)
            DirectionChanged?.Invoke(
                this,
                new DirectionChangedEventArgs(facingDirection));
    }

    public void SetDamageDirection(Vector2 damageDirection)
    {
        if (playerSkills != null && playerSkills.IsDashing())
            return;

        lastDamageSourceDirection = damageDirection;
    }

    // ---------------- MOVEMENT STATE ----------------

    private void UpdateMovementState()
    {
        bool isMoving = movementInput != Vector2.zero;

        if (!wasMovingLastFrame && isMoving)
            MovementStarted?.Invoke(this, EventArgs.Empty);

        if (wasMovingLastFrame && !isMoving)
            MovementStopped?.Invoke(this, EventArgs.Empty);

        wasMovingLastFrame = isMoving;
    }

    // ---------------- SPECIAL ----------------

    public void StartSpecialAttack()
    {
        if (isAttacking) return;

        isUsingSpecialAttack = true;
        rigidbody2DComponent.velocity = Vector2.zero;

        SpecialAttackStarted?.Invoke(this, EventArgs.Empty);
    }

    // ---------------- GETTERS ----------------

    public int GetSwordAttackDamage() => swordAttackDamage;
    public int GetCurrentHealth() => currentHealth;
    public int GetMaxHealth() => maxHealth;
    public Vector2 GetMovementInput() => movementInput;
    public FacingDirection GetFacingDirection() => facingDirection;
}