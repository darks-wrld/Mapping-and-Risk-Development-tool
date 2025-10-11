// PlayerController.cs v1.0
// Changelog: Initial script for player movement, jump, and wall interactions.
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 7f;
    public float jumpForce = 14f;

    [Header("Wall Interaction")]
    public float wallSlidingSpeed = 2f;
    public float wallJumpForceX = 7f;
    public float wallJumpForceY = 12f;
    public Transform wallCheck;
    public LayerMask wallLayer;
    private bool isWallSliding;
    private bool isTouchingWall;

    [Header("State")]
    private Rigidbody2D rb;
    private bool isGrounded;
    public Transform groundCheck;
    public float checkRadius = 0.3f;
    public LayerMask groundLayer;

    private float moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // --- Input Handling ---
        // Replace with your input system (e.g., new Input System or on-screen buttons)
        moveInput = Input.GetAxisRaw("Horizontal"); // Placeholder for left/right input
        if (Input.GetButtonDown("Jump")) // Placeholder for jump input
        {
            HandleJump();
        }

        // --- State Checks ---
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        isTouchingWall = Physics2D.OverlapCircle(wallCheck.position, checkRadius, wallLayer);

        HandleWallSliding();
    }

    void FixedUpdate()
    {
        // --- Movement ---
        if (!isWallSliding)
        {
            rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
        }
    }

    private void HandleJump()
    {
        if (isGrounded)
        {
            rb.velocity = Vector2.up * jumpForce;
            // Trigger Jump Sound
            // AudioManager.Instance.PlaySound("PLAYER_JUMP");
        }
        else if (isWallSliding)
        {
            // Wall Jump
            rb.velocity = new Vector2(wallJumpForceX * -moveInput, wallJumpForceY);
        }
    }

    private void HandleWallSliding()
    {
        if (isTouchingWall && !isGrounded && moveInput != 0)
        {
            isWallSliding = true;
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Clamp(rb.velocity.y, -wallSlidingSpeed, float.MaxValue));
        }
        else
        {
            isWallSliding = false;
        }
    }

    public void Die()
    {
        // Called by GameManager or traps
        Debug.Log("Player has died.");
        // Play death burst animation
        // GameManager.Instance.RestartLevel();
    }
}