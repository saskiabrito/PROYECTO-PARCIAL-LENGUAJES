using UnityEngine;

// Aplica daño al jugador y activa la derrota del nivel cuando pierde las vidas. Responsable: Briana Chang.
public class PlayerVitals : MonoBehaviour
{
    private const float DamageCooldown = 1f;

    [SerializeField] private LevelGameOver gameManager;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip crashSound;

    public int Score => GameManager.Instance.Score;
    public int Health => GameManager.Instance.Health;

    private float damageAllowedAt;
    private Collider2D hitbox;

    private void Awake() => hitbox = GetComponent<Collider2D>();

    public bool IsStandingOn(Collider2D platform) =>
        hitbox.IsTouching(platform) && hitbox.bounds.min.y >= platform.bounds.max.y - 0.05f;

    public void CollectCoin() => GameManager.Instance.CollectCoin();

    public void TakeDamage()
    {
        if (Health == 0 || Time.time < damageAllowedAt)
            return;

        damageAllowedAt = Time.time + DamageCooldown;
        ApplyDamage(1);
    }

    public void LoseAllHealth()
    {
        if (Health > 0)
            ApplyDamage(Health);
    }

    private void ApplyDamage(int damage)
    {
        GameManager.Instance.TakeDamage(damage);
        if (audioSource && crashSound)
            audioSource.PlayOneShot(crashSound);
        if (Health == 0)
            gameManager.GameOver();
    }
}
