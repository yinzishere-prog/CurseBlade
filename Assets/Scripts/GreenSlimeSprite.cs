using System;
using System.Collections;
using UnityEngine;

public class GreenSlimeSprite :
    MonoBehaviour
{
    private const float FLASH_DURATION = 0.1f;

    private const string DIE_TRIGGER =
        "Die";

    private SpriteRenderer spriteRenderer;

    private Animator animator;

    private GreenSlime greenSlime;

    private GreenSlimeHealth
        greenSlimeHealth;

    private void Awake()
    {
        spriteRenderer =
            GetComponent<SpriteRenderer>();

        animator =
            GetComponent<Animator>();

        greenSlime =
            GetComponentInParent<GreenSlime>();

        greenSlimeHealth =
            GetComponentInParent
            <GreenSlimeHealth>();
    }

    private void Start()
    {
        greenSlimeHealth.Damaged +=
            OnDamaged;

        greenSlimeHealth.Died +=
            OnDied;
    }

    private void OnDestroy()
    {
        greenSlimeHealth.Damaged -=
            OnDamaged;

        greenSlimeHealth.Died -=
            OnDied;
    }

    private void OnDamaged(
        object sender,
        GreenSlimeHealth
        .DamagedEventArgs e
    )
    {
        StartCoroutine(
            FlashCoroutine()
        );
    }

    private void OnDied(
        object sender,
        EventArgs e
    )
    {
        animator.SetTrigger(
            DIE_TRIGGER
        );
    }

    private IEnumerator FlashCoroutine()
    {
        spriteRenderer.color =
            Color.red;

        yield return new WaitForSeconds(
            FLASH_DURATION
        );

        spriteRenderer.color =
            Color.green;
    }
}