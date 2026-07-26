using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PhoenixSlash : MonoBehaviour
{
    private const float MOVE_SPEED = 12f;
    private const float LIFE_DURATION = 2f;

    private Rigidbody2D rigidbody2DComponent;
    private GameObject owner;
    private Vector2 moveDirection;
    private int damage;
    private float lifeTimer;

    private void Awake()
    {
        rigidbody2DComponent = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        lifeTimer = LIFE_DURATION;
    }

    private void Update()
    {
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        rigidbody2DComponent.velocity = moveDirection * MOVE_SPEED;
    }

    public void Initialize(Vector2 direction, int damageAmount, GameObject slashOwner)
    {
        moveDirection = direction.normalized;
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        damage = damageAmount;
        owner = slashOwner;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == owner) return;
        
        IDamageable damageable = other.GetComponent<IDamageable>();
        if (damageable == null) return;

        damageable.TakeDamage(damage);
        
        // Classic NES rule: standard projectiles disappear immediately upon impact
        Destroy(gameObject); 
    }
}