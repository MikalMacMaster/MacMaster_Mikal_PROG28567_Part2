
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerVisuals : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer bodyRenderer;
    public PlayerController playerController;

    private readonly int idleStateHash = Animator.StringToHash("Idle");
    private readonly int walkingStateHash = Animator.StringToHash("Walking");
    private readonly int jumpingStateHash = Animator.StringToHash("Jumping");
    private readonly int deathStateHash = Animator.StringToHash("Death");

    private void OnEnable()
    {
        playerController.OnStateChanged += UpdateAnimatorState;
    }

    void Update()
    {
        switch (playerController.GetFacingDirection())
        {
            case PlayerController.FacingDirection.left:
                bodyRenderer.flipX = true;
                break;

            case PlayerController.FacingDirection.right:
                bodyRenderer.flipX = false;
                break;
        }

        UpdateAnimatorState();
    }

    private void UpdateAnimatorState()
    {
        switch (playerController.CurrentState)
        {
            case PlayerController.PlayerState.idle:
                animator.Play(idleStateHash);
                break;

            case PlayerController.PlayerState.walking:
                animator.Play(walkingStateHash);
                break;

            case PlayerController.PlayerState.jumping:
                animator.Play(jumpingStateHash);
                break;

            case PlayerController.PlayerState.dead:
                animator.Play(deathStateHash);
                break;
        }
    }

    private void OnDisable()
    {
        playerController.OnStateChanged -= UpdateAnimatorState;
    }
}
