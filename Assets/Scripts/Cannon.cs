using UnityEngine;

/// <summary>
/// Cannon — atira uma CannonBall de tempos em tempos.
///
/// Setup:
///   - Adicione este script no GameObject do canhão
///   - Crie um Prefab da bola de canhão com o script CannonBall.cs
///   - Crie um filho "FirePoint" no canhão, posicionado na boca do cano
///   - Animator precisa do Trigger "Fire" (Idle → Fire → Idle com Has Exit Time = ON)
/// </summary>
[RequireComponent(typeof(Animator))]
public class Cannon : MonoBehaviour
{
    [Header("Shooting")]
    public GameObject cannonBallPrefab; // prefab com CannonBall.cs
    public Transform firePoint;        // ponto de saída da bala
    public float fireInterval = 3f;// segundos entre cada tiro
    public float ballSpeed = 8f;
    public bool shootLeft = true; // direção do tiro

    private Animator anim;
    private float timer;

    private static readonly int TrigFire = Animator.StringToHash("Fire");

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void Start()
    {
        // Começa o timer já adiantado pra primeiro tiro ser mais rápido (opcional)
        timer = fireInterval * 0.5f;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= fireInterval)
        {
            timer = 0f;
            Shoot();
        }
    }

    void Shoot()
    {
        anim.SetTrigger(TrigFire);

        if (cannonBallPrefab == null || firePoint == null) return;

        GameObject ball = Instantiate(cannonBallPrefab, firePoint.position, Quaternion.identity);
        CannonBall cb = ball.GetComponent<CannonBall>();
        if (cb != null)
            cb.Launch(shootLeft ? Vector2.left : Vector2.right, ballSpeed);

        // Ignora colisão entre a bala e todos os colliders do canhão
        foreach (Collider2D cannonCol in GetComponentsInChildren<Collider2D>())
        {
            foreach (Collider2D ballCol in ball.GetComponentsInChildren<Collider2D>())
                Physics2D.IgnoreCollision(ballCol, cannonCol);
        }
    }
}