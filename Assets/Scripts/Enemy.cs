using UnityEngine;

/// <summary>
/// Setup de colliders:
///   - Box Collider 2D no GameObject raiz → corpo, Is Trigger = false
///   - Box Collider 2D num filho "HeadHitbox" → topo, Is Trigger = true
///     com o script EnemyHeadHitbox.cs anexado
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class Enemy : MonoBehaviour
{
    [Header("Patrol")]
    public float moveSpeed = 2f;
    public float wallCheckDist = 0.6f;
    public float edgeCheckDist = 0.4f;
    public LayerMask wallLayer;

    [Header("Damage")]
    public int damageToPlayer = 1;
    public float stompBounce = 8f;

    [Header("Death")]
    public float deathAnimDuration = 0.4f;

    // Components
    private Rigidbody2D rb;
    private Animator anim;
    private Collider2D col;

    // State
    private int direction = 1;
    public bool IsDead { get; private set; }

    // Animator hashes
    private static readonly int AnimWalk = Animator.StringToHash("Walk");
    private static readonly int AnimDead = Animator.StringToHash("Die");

    // ── Unity Lifecycle ───────────────────────────────────────────────────────

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        col = GetComponent<Collider2D>();

        rb.freezeRotation = true;
    }

    void Start()
    {
        anim.SetTrigger(AnimWalk);
        FaceDirection();
    }

    void FixedUpdate()
    {
        if (IsDead) return;

        if (HitWall() || AtEdge())
            Flip();

        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    // ── Collision (lateral) ───────────────────────────────────────────────────

    void OnCollisionEnter2D(Collision2D col2d)
    {
        if (IsDead) return;

        PlayerController player = col2d.gameObject.GetComponent<PlayerController>();
        if (player == null) return;

        // Qualquer contato com o corpo principal = dano lateral
        player.TakeDamage(damageToPlayer);
    }

    // ── Patrol Helpers ────────────────────────────────────────────────────────

    bool HitWall()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right * direction, wallCheckDist, wallLayer);
        return hit.collider != null;
    }

    bool AtEdge()
    {
        Vector2 origin = (Vector2)transform.position + Vector2.right * direction * wallCheckDist;
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, edgeCheckDist, wallLayer);
        return hit.collider == null;
    }

    void Flip()
    {
        direction *= -1;
        FaceDirection();
    }

    void FaceDirection()
    {
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * direction;
        transform.localScale = s;
    }

    // ── Death (público para EnemyHeadHitbox chamar) ───────────────────────────

    public void Die()
    {
        if (IsDead) return;
        IsDead = true;

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;
        col.enabled = false;

        anim.SetTrigger(AnimDead);

        Destroy(gameObject, deathAnimDuration);
    }

    // ── Gizmos ────────────────────────────────────────────────────────────────

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, Vector3.right * direction * wallCheckDist);

        Gizmos.color = Color.yellow;
        Vector3 edgeOrigin = transform.position + Vector3.right * direction * wallCheckDist;
        Gizmos.DrawRay(edgeOrigin, Vector3.down * edgeCheckDist);
    }
}