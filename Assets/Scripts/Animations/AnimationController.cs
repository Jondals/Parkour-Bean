using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationController : MonoBehaviour
{
    public Animator animator;
    private PlayerMovement playerMovement;

    private void Start()
    {
        // Attempt to get the PlayerMovement component
        playerMovement = GetComponent<PlayerMovement>();

        // Check if the Animator and PlayerMovement components are assigned
        if (animator == null)
        {
            Debug.LogError("Animator component is not assigned.");
        }

        if (playerMovement == null)
        {
            Debug.LogError("PlayerMovement component is not found on this GameObject.");
        }
    }

    private void Update()
    {
        // Update animator parameters based on the player's movement state
        if (animator != null && playerMovement != null)
        {
            UpdateAnimatorState();
        }
    }

    private void UpdateAnimatorState()
    {
        // Reset all parameters to false
        animator.SetBool("isWalking", false);
        animator.SetBool("isSprinting", false);
        animator.SetBool("isCrouching", false);
        animator.SetBool("isSliding", false);
        animator.SetBool("isWallRunning", false);
        animator.SetBool("isAir", false);
        animator.SetBool("isIdle", false); // Ensure idle is also reset

        switch (playerMovement.state)
        {
            case PlayerMovement.MovementState.walking:
                animator.SetBool("isWalking", true);
                break;
            case PlayerMovement.MovementState.sliding:
                animator.SetBool("isSliding", true);
                break;
            case PlayerMovement.MovementState.wallrunning:
                animator.SetBool("isWallRunning", true);
                break;
            case PlayerMovement.MovementState.air:
                animator.SetBool("isAir", true);
                break;
            case PlayerMovement.MovementState.idle:
                animator.SetBool("isIdle", true); // Set idle to true
                break;
        }
    }
}