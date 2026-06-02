using UnityEngine;

/// <summary>
/// Coloque este script no GameObject do elevador.
/// Ele detecta quando o player está em cima e o move junto com a plataforma,
/// independente de como a plataforma se move (Animator, script, etc).
///
/// Setup:
///   - O elevador precisa de um Collider2D normal (não trigger)
///   - Adicione uma Layer "Platform" no elevador (recomendado)
///   - O player pode ficar na Layer "Player"
/// </summary>
public class MovingPlatform : MonoBehaviour
{
    [Tooltip("Layer do player para detecção")]
    public LayerMask playerLayer;

    [Tooltip("Distância acima do collider para checar se o player está em cima")]
    public float topCheckHeight = 0.1f;
    public float topCheckWidth = 0.8f; // relativo ao tamanho do collider

    private Transform passengerTransform;
    private Vector3 lastPosition;
    private Collider2D platformCollider;

    void Awake()
    {
        platformCollider = GetComponent<Collider2D>();
        lastPosition = transform.position;
    }

    void LateUpdate()
    {
        Vector3 delta = transform.position - lastPosition;

        if (passengerTransform != null && delta != Vector3.zero)
        {
            // Move o player exatamente o mesmo delta da plataforma
            passengerTransform.position += delta;
        }

        lastPosition = transform.position;

        // Atualiza quem está em cima a cada frame
        CheckPassenger();
    }

    void CheckPassenger()
    {
        if (platformCollider == null) return;

        Bounds b = platformCollider.bounds;

        // Raycast em área acima do topo da plataforma
        Vector2 origin = new Vector2(b.center.x, b.max.y + topCheckHeight * 0.5f);
        Vector2 size = new Vector2(b.size.x * topCheckWidth, topCheckHeight);

        Collider2D hit = Physics2D.OverlapBox(origin, size, 0f, playerLayer);

        passengerTransform = hit != null ? hit.transform : null;
    }

    void OnDrawGizmosSelected()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col == null) return;

        Bounds b = col.bounds;
        Gizmos.color = Color.cyan;
        Vector3 center = new Vector3(b.center.x, b.max.y + topCheckHeight * 0.5f, 0f);
        Vector3 size = new Vector3(b.size.x * topCheckWidth, topCheckHeight, 0f);
        Gizmos.DrawWireCube(center, size);
    }
}