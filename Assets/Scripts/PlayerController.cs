using UnityEngine;
using System.Collections;

/// <summary>
/// Animator Parameters necessários:
///   - Trigger: "Run"
///   - Trigger: "Idle"
///   - Trigger: "Jump"
///   - Trigger: "Fall"
///   - Trigger: "Land"
///   - Trigger: "Hit"
///   - Trigger: "Die"
///
/// Animator - Hit:
///   - Any State → Hit : trigger Hit (Can Transition To Self = false)
///   - Hit → Idle/Run  : Has Exit Time = ON (deixa o clip tocar 1x)
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Invencibilidade")]
    public float iFramesDuration = 1f; // segundos de invencibilidade após tomar dano

    // Components
    private Rigidbody2D rb;
    private Animator anim;

    // State
    private float horizontalInput;
    private bool isGrounded;
    private bool wasGrounded;
    private bool isMoving;
    private bool wasMoving;
    private bool isFacingRight = true;
    private bool isInvincible = false;

    // Animator trigger hashes
    private static readonly int TrigRun = Animator.StringToHash("Run");
    private static readonly int TrigIdle = Animator.StringToHash("Idle");
    private static readonly int TrigJump = Animator.StringToHash("Jump");
    private static readonly int TrigFall = Animator.StringToHash("Fall");
    private static readonly int TrigLand = Animator.StringToHash("Land");
    private static readonly int TrigHit = Animator.StringToHash("Hit");
    private static readonly int TrigDie = Animator.StringToHash("Die");

    private bool sentFall;

    // ── Unity Lifecycle ───────────────────────────────────────────────────────

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        PhysicsMaterial2D noBounceMat = new PhysicsMaterial2D("NoBounceMat");
        noBounceMat.bounciness = 0f;
        noBounceMat.friction = 0f;
        rb.sharedMaterial = noBounceMat;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        horizontalInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump") && isGrounded)
            Jump();

        HandleFlip();
        UpdateAnimations();
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    // ── Private Methods ───────────────────────────────────────────────────────

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        ClearMovementTriggers();
        anim.SetTrigger(TrigJump);
        sentFall = false;
    }

    void HandleFlip()
    {
        if (horizontalInput > 0f && !isFacingRight) Flip();
        else if (horizontalInput < 0f && isFacingRight) Flip();
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 s = transform.localScale;
        s.x *= -1f;
        transform.localScale = s;
    }

    void UpdateAnimations()
    {
        if (!isGrounded && !sentFall && rb.linearVelocity.y < -0.1f)
        {
            sentFall = true;
            ClearMovementTriggers();
            anim.SetTrigger(TrigFall);
        }

        if (isGrounded && !wasGrounded)
        {
            sentFall = false;
            ClearMovementTriggers();
            anim.SetTrigger(TrigLand);

            if (Mathf.Abs(horizontalInput) > 0.01f)
                anim.SetTrigger(TrigRun);
            else
                anim.SetTrigger(TrigIdle);

            wasMoving = Mathf.Abs(horizontalInput) > 0.01f;
        }

        if (isGrounded)
        {
            bool moving = Mathf.Abs(horizontalInput) > 0.01f;

            if (moving && !wasMoving)
            {
                ClearMovementTriggers();
                anim.SetTrigger(TrigRun);
            }
            else if (!moving && wasMoving)
            {
                ClearMovementTriggers();
                anim.SetTrigger(TrigIdle);
            }

            wasMoving = moving;
        }

        isMoving = Mathf.Abs(horizontalInput) > 0.01f;
    }

    void ClearMovementTriggers()
    {
        anim.ResetTrigger(TrigRun);
        anim.ResetTrigger(TrigIdle);
        anim.ResetTrigger(TrigJump);
        anim.ResetTrigger(TrigFall);
        anim.ResetTrigger(TrigLand);
        anim.ResetTrigger(TrigHit);
    }

    IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        yield return new WaitForSeconds(iFramesDuration);
        isInvincible = false;
    }

    // ── Public API ────────────────────────────────────────────────────────────

    public void TakeDamage(int amount = 1)
    {
        if (isInvincible) return;
        if (GameManager.Instance == null) return;

        GameManager.Instance.LoseLife(amount);

        if (GameManager.Instance.IsGameOver)
        {
            ClearMovementTriggers();
            anim.SetTrigger(TrigDie);
            return;
        }

        // Toca Hit e inicia iframes
        ClearMovementTriggers();
        anim.SetTrigger(TrigHit);
        StartCoroutine(InvincibilityFrames());
    }

    /// <summary>Congela/descongela o player (usado pelo GameManager no menu).</summary>
    public void SetFrozen(bool frozen)
    {
        enabled = !frozen;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = frozen ? RigidbodyType2D.Static : RigidbodyType2D.Dynamic;
    }

    // ── Gizmos ────────────────────────────────────────────────────────────────

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}