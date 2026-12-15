using UnityEngine;

[RequireComponent(typeof(PlayerVitals))]
// Detecta caídas, peligros y contacto con enemigos. Responsable: Briana Chang.
public class PlayerCollision : MonoBehaviour
{
    [SerializeField] private float fallLimitY = -5.6f;

    private PlayerVitals vitals;
    private Rigidbody2D body;
    private Collider2D playerCollider;

    private void Awake()
    {
        vitals = GetComponent<PlayerVitals>();
        body = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    private void FixedUpdate()
    {
        if (transform.position.y < fallLimitY)
            vitals.LoseAllHealth();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
            vitals.TakeDamage();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
            vitals.TakeDamage();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (vitals.Health > 0 && other.TryGetComponent(out EnemyDamage enemy))
        {
            if (body.linearVelocity.y < 0f &&
                playerCollider.bounds.center.y > other.bounds.max.y &&
                playerCollider.bounds.min.y >= other.bounds.max.y - 0.2f)
            {
                enemy.Defeat();
                body.linearVelocity = new Vector2(body.linearVelocity.x, 5f);
            }
            else
            {
                vitals.TakeDamage();
            }
        }
    }
}
