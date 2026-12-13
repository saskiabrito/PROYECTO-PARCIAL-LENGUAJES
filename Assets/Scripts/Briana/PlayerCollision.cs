using UnityEngine;

[RequireComponent(typeof(PlayerVitals))]
// Detecta caídas, peligros y contacto con enemigos. Responsable: Briana Chang.
public class PlayerCollision : MonoBehaviour
{
    [SerializeField] private float fallLimitY = -5.6f;

    private PlayerVitals vitals;

    private void Awake()
    {
        vitals = GetComponent<PlayerVitals>();
    }

    private void FixedUpdate()
    {
        if (transform.position.y < fallLimitY)
            vitals.LoseAllHealth();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
            vitals.LoseAllHealth();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
            vitals.LoseAllHealth();
        else if (other.TryGetComponent(out EnemyDamage _))
            vitals.TakeDamage();
    }
}
