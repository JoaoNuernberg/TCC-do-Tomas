using UnityEngine;

/// <summary>
/// Coloque este script no GameObject filho "HeadHitbox" do inimigo.
/// Esse GO deve ter um Box Collider 2D com Is Trigger = true,
/// posicionado e dimensionado para cobrir só o topo do inimigo.
/// </summary>
public class EnemyHeadHitbox : MonoBehaviour
{
    private Enemy enemy;

    void Awake()
    {
        enemy = GetComponentInParent<Enemy>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (enemy == null || enemy.IsDead) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) return;

        Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();

        // Só conta como stomp se o player estiver caindo
        if (playerRb != null && playerRb.linearVelocity.y < -0.5f)
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, enemy.stompBounce);
            enemy.Die();
        }
    }
}