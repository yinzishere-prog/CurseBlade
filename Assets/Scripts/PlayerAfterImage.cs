using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAfterImage : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    private float lifeTimer = 0.2f;

    private void Awake()
    {
        spriteRenderer =
            GetComponent<SpriteRenderer>();
    }

    private void Update(){
        lifeTimer -= Time.deltaTime;

        Color color = spriteRenderer.color;
        color.a = lifeTimer / 0.2f;

        spriteRenderer.color = color;

        if (lifeTimer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    public void Initialize(Sprite sprite){
        spriteRenderer.sprite = sprite;
    }
}
