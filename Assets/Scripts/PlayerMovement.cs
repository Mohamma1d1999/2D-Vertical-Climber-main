using UnityEngine;
using UnityEngine.Events;

public class PlayerMovement : MonoBehaviour
{
    // ==================== VARIABLES ====================

    [Header("Movement Settings")]
    public float moveSpeed = 5f;         // Player movement speed
    public float jumpForce = 10f;        // Jump force applied to player
    public Transform groundCheck;        // Point to check if player is grounded
    public LayerMask groundLayer;        // Layer mask for ground detection
    public int extraJumpsValue = 1;      // Number of extra jumps allowed
    public float fallMultiplier = 2.5f;  // Multiplier for faster falling
    public float lowJumpMultiplier = 2f; // Multiplier for short jump release

    [Header("Death Event")]
    public UnityEvent onPlayerDeath = new UnityEvent();

    [Header("Invincibility Settings")]
    private bool isInvincible = false;       // Is player currently invincible?
    private float invincibleDuration = 1.5f; // How long invincibility lasts

    // Private variables
    private Rigidbody2D rb;                  // Rigidbody2D component
    private float moveInput;                 // Horizontal movement input
    private bool isGrounded;                 // Is player on the ground?
    private float groundCheckRadius = 0.2f;  // Radius for ground check circle
    private int extraJumps;                  // Remaining extra jumps

    [Header("Animation")]
    public Animator animator;                // Animator component reference

    // ==================== START ====================
    void Start()
    {
        // Get required components
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Initialize extra jumps
        extraJumps = extraJumpsValue;
    }

    // ==================== UPDATE ====================
    void Update()
    {
        // --- Ground Check ---
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position, groundCheckRadius, groundLayer);

        // Reset extra jumps when player lands
        if (isGrounded)
        {
            extraJumps = extraJumpsValue;
        }

        // --- Movement Input ---
        moveInput = Input.GetAxis("Horizontal");

        // --- Jump Input ---
        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded)
            {
                Jump();
            }
            else if (extraJumps > 0)
            {
                Jump();
                extraJumps--;
            }
        }

        // --- Update Animations ---
        animator.SetFloat("Speed", Mathf.Abs(moveInput));
        animator.SetBool("IsGrounded", isGrounded);

        if (!isGrounded)
        {
            animator.SetFloat("VerticalVelocity", rb.linearVelocity.y);
        }

        // --- Flip Sprite Based on Direction ---
        Vector3 scale = transform.localScale;
        if (moveInput > 0)
        {
            scale.x = Mathf.Abs(scale.x);   // Face right
        }
        else if (moveInput < 0)
        {
            scale.x = -Mathf.Abs(scale.x);  // Face left
        }
        transform.localScale = scale;
    }

    // ==================== FIXED UPDATE ====================
    void FixedUpdate()
    {
        // Apply horizontal movement
        rb.linearVelocity = new Vector2(
            moveInput * moveSpeed, rb.linearVelocity.y);

        // Better jump feel
        if (rb.linearVelocity.y < 0)
        {
            // Falling — fall faster
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y *
                (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetButton("Jump"))
        {
            // Released jump early — fall sooner
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y *
                (lowJumpMultiplier - 1) * Time.deltaTime;
        }
    }

    // ==================== JUMP ====================
    void Jump()
    {
        // Set velocity directly for responsive jump
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        // Trigger jump animation
        animator.SetTrigger("Jump");
    }

    // ==================== TAKE DAMAGE ====================
    public void TakeDamage(int damage)
    {
        // Ignore damage if invincible
        if (isInvincible) return;

        // Apply damage to health
        PlayerHealth health = GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(damage);
        }

        // Start invincibility frames
        isInvincible = true;
        Invoke("ResetInvincibility", invincibleDuration);
    }

    // Reset invincibility after duration
    void ResetInvincibility()
    {
        isInvincible = false;
    }

    // ==================== TRIGGER DETECTION ====================
    void OnTriggerEnter2D(Collider2D other)
    {
        // --- Fall Zone ---
        if (other.gameObject.CompareTag("FallZone"))
        {
            // If bomb, let bomb handle logic
            if (other.gameObject.GetComponent<Bomb>() != null)
            {
                return;
            }

            // Deal damage and respawn instead of instant death
            RespawnManager respawnManager = FindObjectOfType<RespawnManager>();
            if (respawnManager != null)
            {
                respawnManager.PlayerFell();
            }
            else
            {
                // No respawn manager — show death panel directly
                GameUIManager uiManager = FindObjectOfType<GameUIManager>();
                if (uiManager != null)
                {
                    uiManager.ShowDeathPanel();
                }
                Time.timeScale = 0f;
            }
        }
        // --- Win Zone ---
        else if (other.gameObject.CompareTag("WinZone"))
        {
            GameUIManager uiManager = FindObjectOfType<GameUIManager>();
            if (uiManager != null)
            {
                uiManager.ShowWinPanel();
            }
            Debug.Log("You win!");
            Time.timeScale = 0f;
        }
        // --- Enemy or Obstacle ---
        else if (other.gameObject.CompareTag("Enemy") ||
                 other.gameObject.CompareTag("Obstacle"))
        {
            // Deal 1 damage to player
            TakeDamage(1);
        }
    }

    // ==================== GIZMOS ====================
    void OnDrawGizmosSelected()
    {
        // Draw ground check circle in Scene view
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}