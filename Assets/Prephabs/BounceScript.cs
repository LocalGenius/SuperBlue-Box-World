
using UnityEngine;
using System.Collections;

public class BounceObject : MonoBehaviour
{
    public float bounceForce = 25f;
    public float bounceDuration = 0.3f;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.GetComponent<Rigidbody2D>();
            PlayerMovement player = collision.GetComponent<PlayerMovement>();

            if (playerRb != null && player != null)
            {
                float direction = transform.localScale.x < 0 ? -1f : 1f;
                StartCoroutine(Bounce(playerRb, player, direction));
            }
        }
    }

    IEnumerator Bounce(Rigidbody2D playerRb, PlayerMovement player, float direction)
    {
        player.isBouncing = true;

        playerRb.linearVelocity = new Vector2(
            direction * bounceForce,
            0f
        );

        yield return new WaitForSeconds(bounceDuration);

        player.isBouncing = false;
    }
}