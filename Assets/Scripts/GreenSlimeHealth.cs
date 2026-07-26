using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GreenSlimeHealth :
    MonoBehaviour,
    IDamageable
{
    
    [SerializeField]private int MAX_HEALTH = 16;

    [SerializeField]
    private const float KNOCKBACK_FORCE = 4f;

    [SerializeField]
    private float deathDelay = 0.6f;

    private int currentHealth;

    private Rigidbody2D rigidbody2DComponent;

    private Transform playerTransform;

    private GreenSlime greenSlime;

    private Vector2 lastDamageDirection;

    public class DamagedEventArgs
        : EventArgs
    {
        public Vector2 DamageDirection { get; }

        public DamagedEventArgs(
            Vector2 damageDirection
        )
        {
            DamageDirection =
                damageDirection;
        }
    }

    public event EventHandler<DamagedEventArgs> Damaged;

    public event EventHandler<EventArgs> Died;

    private void Awake()
    {
        currentHealth = MAX_HEALTH;

        rigidbody2DComponent =
            GetComponent<Rigidbody2D>();

        greenSlime =
            GetComponent<GreenSlime>();

        GameObject player =
            GameObject.FindGameObjectWithTag(
                "Player"
            );

        playerTransform =
            player.transform;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        CalculateDamageDirection();

        ApplyKnockback();

        greenSlime.StartKnockback();

        Damaged?.Invoke(
            this,
            new DamagedEventArgs(
                lastDamageDirection
            )
        );

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void CalculateDamageDirection()
    {
        lastDamageDirection =
            (
                (Vector2)transform.position -
                (Vector2)playerTransform.position
            ).normalized;
    }

    private void ApplyKnockback()
    {
        rigidbody2DComponent.velocity =
            Vector2.zero;

        rigidbody2DComponent.AddForce(
            lastDamageDirection *
            KNOCKBACK_FORCE,
            ForceMode2D.Impulse
        );
    }

    private void Die()
    {
        greenSlime.Die();

        Died?.Invoke(
            this,
            EventArgs.Empty
        );

        Destroy(
            gameObject,
            deathDelay
        );
    }
}