using UnityEngine;

/// <summary>
/// CannonBall — se move em linha reta e causa dano ao tocar no player.
///
/// Setup do Prefab:
///   - SpriteRenderer com a sprite da bola
///   - Rigidbody2D: Body Type = Kinematic, Collision Detection = Continuous
///   - Collider2D (Circle ou Box): Is Trigger = true
///   - Este script
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class CannonBall : MonoBehaviour
{
    [Header("Settings")]
    public int damage = 1;
    public float maxLifetime = 10f; // destrói se não acertar nada

    private Rigidbody2D rb;
    private Vector2 moveDir;
    private float speed;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, maxLifetime);
    }

    /// <summary>Chamado pelo Cannon logo após o Instantiate.</summary>
    public void Launch(Vector2 direction, float ballSpeed)
    {
        moveDir = direction.normalized;
        speed = ballSpeed;

        // Vira o sprite se necessário
        if (direction.x > 0)
        {
            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x);
            transform.localScale = s;
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveDir * speed * Time.fixedDeltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Destrói ao bater em qualquer outra coisa (chão, parede, etc.)
        // Filtre pela tag ou layer se não quiser destruir ao tocar em tudo
        if (!other.isTrigger)
            Destroy(gameObject);
    }
}