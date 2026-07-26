using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GreenSlime : MonoBehaviour
{
    private const float MOVE_SPEED = 1f;
    private const float KNOCKBACK_DURATION = 0.2f;

    private Transform playerTransform;

    private Rigidbody2D rigidbody2DComponent;
    private Animator animator;

    private bool isDead;

    private float knockbackTimer;

    public event EventHandler<EventArgs>
        KnockbackStarted;

    public event EventHandler<EventArgs>
        Died;

    private void Awake()
    {
        rigidbody2DComponent =
            GetComponent<Rigidbody2D>();

        animator =
            GetComponentInChildren<Animator>();

        GameObject player =
            GameObject.FindGameObjectWithTag(
                "Player"
            );

        playerTransform = player.transform;
    }

    private void FixedUpdate()
    {
        if (isDead || playerTransform == null)
            return;

        if (knockbackTimer > 0f)
        {
            knockbackTimer -=
                Time.fixedDeltaTime;

            return;
        }

        MoveToPlayer();
    }

    private void MoveToPlayer()
    {
        Vector2 direction =
            (
                playerTransform.position -
                transform.position
            ).normalized;

        rigidbody2DComponent.velocity =
            direction * MOVE_SPEED;

        animator.SetBool(
            "IsMoving",
            true
        );
    }

    public void StartKnockback()
    {
        knockbackTimer =
            KNOCKBACK_DURATION;

        KnockbackStarted?.Invoke(
            this,
            EventArgs.Empty
        );
    }

    public void Die()
    {
        isDead = true;

        rigidbody2DComponent.velocity =
            Vector2.zero;

        animator.SetBool(
            "IsMoving",
            false
        );

        Died?.Invoke(
            this,
            EventArgs.Empty
        );
    }
}