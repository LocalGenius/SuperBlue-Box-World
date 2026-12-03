using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 15f;
    public float jumpForce = 30f;
    public bool canJump;

    public Rigidbody2D rb;
    public Animator animator;
    private SpriteRenderer spriteRenderer;

    public float idleDelay = 3f;
    private float idleTimer = 0f;
    private bool idlePlayed = false;
    public bool isBouncing = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        // LEFT AND RIGHT MOVEMENT
        float move = 0f;

        if (Keyboard.current.aKey.isPressed)
        {
            move = -1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            move = 1f;
        }
        
        if (!isBouncing)
        {
            rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);
        }
        
        if (move < 0f)
        {
            spriteRenderer.flipX = true;
        }
        else if (move > 0f)
        {
            spriteRenderer.flipX = false;
        }
        
        // JUMPING
        if (Keyboard.current.spaceKey.wasPressedThisFrame && canJump)
        {
            animator.ResetTrigger("Landing");
            animator.ResetTrigger("DoIdle");

            animator.SetBool("Falling", false);
            animator.SetBool("IsMoveing", false);

            idleTimer = 0f;
            idlePlayed = false;

            animator.SetTrigger("Jump");

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            
            canJump = false;

        }
        if (!canJump && rb.linearVelocity.y < -0.1f && !idlePlayed)
        {
            animator.SetBool("Falling", true);
            animator.ResetTrigger("Jump");
        }

        if (move != 0f)
        {       
            idleTimer = 0f;
            idlePlayed = false;

            animator.ResetTrigger("DoIdle");
            animator.SetBool("IsMoveing", true);
        }
        else
        {
            animator.SetBool("IsMoveing", false);

            if (!idlePlayed)
            {
                idleTimer += Time.deltaTime;

                if (idleTimer >= idleDelay)
                {
                    animator.SetTrigger("DoIdle");
                    idlePlayed = true;
                }
            }
        }
    }


}