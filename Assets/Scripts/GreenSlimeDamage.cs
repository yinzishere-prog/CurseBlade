using UnityEngine;

public class GreenSlimeDamage
    : MonoBehaviour
{
    private const int DAMAGE = 2;

    private void OnCollisionStay2D(
        Collision2D collision
    )
    {
        Player player =
            collision.gameObject
            .GetComponent<Player>();

        if (player == null)
            return;

        Vector2 damageDirection =
            (
                player.transform.position -
                transform.position
            ).normalized;

        player.SetDamageDirection(
            damageDirection
        );

        player.TakeDamage(
            DAMAGE
        );
    }
}