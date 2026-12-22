using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationsController : MonoBehaviour
{
    private PlayerMovement movement;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    


    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

    }
   
    void Update()
    {

        //animacje (oby nic nie zjebały)

        if (!movement.isAnchored && !movement.isWallGrabbing)
        {
            if (movement.moveInput != 0 && spriteRenderer != null)
            {
                spriteRenderer.flipX = (movement.moveInput < 0);
            }

        }

        animator.SetBool("isWalking", movement.moveInput != 0 && movement.isGrounded);
        animator.SetBool("isGrounded", movement.isGrounded);
        animator.SetBool("isAnchored", movement.isAnchored);
        animator.SetBool("isWallGrabbing", movement.isWallGrabbing);
        animator.SetBool("isPullingRope", movement.isPullingRope);

    }
}