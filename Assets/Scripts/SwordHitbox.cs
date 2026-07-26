using System.Collections.Generic;
using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    private const int DAMAGE = 6;

    private readonly HashSet<IDamageable> hitTargets =
        new HashSet<IDamageable>();

    private void OnEnable()
    {
        hitTargets.Clear();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        IDamageable damageable =
            other.GetComponentInParent<IDamageable>();

        if (damageable == null)
            return;

        if (hitTargets.Contains(damageable))
            return;

        hitTargets.Add(damageable);

        Debug.Log("Hit: " + other.name);

        damageable.TakeDamage(DAMAGE);
    }
}