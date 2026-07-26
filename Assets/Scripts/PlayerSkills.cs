using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerSkills : MonoBehaviour
{
    [SerializeField] private float DASH_FORCE = 15f;
    private const float DASH_DURATION = 0.2f;
    private const float DASH_COOLDOWN = 0.6f;
    private const float DODGE_RECOVERY_DURATION = 0.12f;
    private const float DASH_START_HITSTOP_DURATION = 0.04f;

    [SerializeField] private AudioClip dashClip;

    [Header("NES Key Mapping (B Button)")]
    [SerializeField] private KeyCode dashKey = KeyCode.X; 

    private Rigidbody2D rigidbody2DComponent;
    private AudioSource audioSource;
    private Player player;
    private Vector2 dashDirection;

    private bool isDashing;
    private bool isRecoveringFromDodge;
    private bool canDash = true;

    private float dashTimer;
    private float dashCooldownTimer;
    private float dodgeRecoveryTimer;

    public event EventHandler<EventArgs> DashStarted;
    public event EventHandler<EventArgs> DashEnded;

    private void Awake()
    {
        rigidbody2DComponent = GetComponent<Rigidbody2D>();
        player = GetComponent<Player>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        HandleDashInput();
        UpdateDashCooldown();
        UpdateDodgeRecovery();
    }

    private void FixedUpdate()
    {
        HandleDashMovement();
    }

    private void HandleDashInput()
    {
        if (isRecoveringFromDodge || !canDash || isDashing) return;

        // Handles Keyboard X or Gamepad B Button (Fire2 Slot)
        if (Input.GetKeyDown(dashKey) || Input.GetButtonDown("Fire2"))
        {
            // Ensure we aren't simultaneously pushing A to fire special attack
            if (Input.GetKey(KeyCode.Z) || Input.GetButton("Fire1")) return;

            TryStartDash();
        }
    }

    private void TryStartDash()
    {
        dashDirection = player.GetMovementInput();

        // Retro feel: If idle, dash in the current direction the player is looking
        if (dashDirection == Vector2.zero)
        {
            switch (player.GetFacingDirection())
            {
                case Player.FacingDirection.Up: dashDirection = Vector2.up; break;
                case Player.FacingDirection.Down: dashDirection = Vector2.down; break;
                case Player.FacingDirection.Left: dashDirection = Vector2.left; break;
                case Player.FacingDirection.Right: dashDirection = Vector2.right; break;
            }
        }

        StartDash();
    }

    private void StartDash()
    {
        isDashing = true;
        canDash = false;
        dashTimer = DASH_DURATION;

        rigidbody2DComponent.velocity = Vector2.zero;
        player.SetFacingDirection(dashDirection);

        StartCoroutine(DashStartHitstopCoroutine());
        DashStarted?.Invoke(this, EventArgs.Empty);
        audioSource.clip = dashClip;
        audioSource.Play();
    }

    private System.Collections.IEnumerator DashStartHitstopCoroutine()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(DASH_START_HITSTOP_DURATION);
        Time.timeScale = 1f;
    }

    private void HandleDashMovement()
    {
        if (!isDashing) return;

        dashTimer -= Time.fixedDeltaTime;
        rigidbody2DComponent.velocity = dashDirection * DASH_FORCE;

        if (dashTimer <= 0f)
        {
            EndDash();
        }
    }

    private void EndDash()
    {
        isDashing = false;
        isRecoveringFromDodge = true;
        dodgeRecoveryTimer = DODGE_RECOVERY_DURATION;

        rigidbody2DComponent.velocity = Vector2.zero;
        dashCooldownTimer = DASH_COOLDOWN;

        DashEnded?.Invoke(this, EventArgs.Empty);
    }

    private void UpdateDashCooldown()
    {
        if (canDash || isDashing) return;

        dashCooldownTimer -= Time.deltaTime;
        if (dashCooldownTimer <= 0f)
        {
            canDash = true;
        }
    }

    private void UpdateDodgeRecovery()
    {
        if (!isRecoveringFromDodge) return;

        dodgeRecoveryTimer -= Time.deltaTime;
        if (dodgeRecoveryTimer <= 0f)
        {
            isRecoveringFromDodge = false;
        }
    }

    public bool IsDashing() => isDashing;
}