
using UnityEngine;

public class GroundDetection : MonoBehaviour
{
    public PlayerMovement playerMovement;

    private void CheckGround(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            if (playerMovement.rb.linearVelocity.y <= 0 &&
                !playerMovement.canJump)
            {
                playerMovement.canJump = true;

                playerMovement.animator.SetBool("Falling", false);
                playerMovement.animator.ResetTrigger("Jump");
                playerMovement.animator.SetTrigger("Landing");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        CheckGround(collision);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        CheckGround(collision);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            playerMovement.canJump = false;
        }
    }
}