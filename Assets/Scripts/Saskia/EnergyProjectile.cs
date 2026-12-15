using UnityEngine;

// Propósito: Controla el movimiento e impacto de proyectiles de energía para jugador o enemigos. | Autor: Saskia
[RequireComponent(typeof(Collider2D), typeof(Rigidbody2D))]
public sealed class EnergyProjectile : MonoBehaviour
{
    public enum ProjectileFaction
    {
        Player,
        Enemy
    }

    [SerializeField] private float speed = 8.5f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float maxLifetime = 2.2f;
    [SerializeField] private LayerMask blockingLayers;

    private Rigidbody2D body;
    private Vector2 moveDirection = Vector2.right;
    private ProjectileFaction faction = ProjectileFaction.Player;
    private float expiresAt;

    public float Speed
    {
        get => speed;
        set => speed = Mathf.Clamp(value, 1f, 25f);
    }

    public int Damage
    {
        get => damage;
        set => damage = Mathf.Max(1, value);
    }

    public float MaxLifetime
    {
        get => maxLifetime;
        set => maxLifetime = Mathf.Clamp(value, 0.2f, 10f);
    }

    private void Awake()
    {
        Speed = speed;
        Damage = damage;
        MaxLifetime = maxLifetime;
        body = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction, ProjectileFaction ownerFaction)
    {
        moveDirection = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
        faction = ownerFaction;
        expiresAt = Time.time + MaxLifetime;
        body.linearVelocity = moveDirection * Speed;

        if (TryGetComponent(out SpriteRenderer sprite))
        {
            sprite.flipX = moveDirection.x < 0f;
            sprite.color = faction == ProjectileFaction.Player
                ? new Color(0.35f, 0.9f, 1f, 1f)
                : new Color(1f, 0.45f, 0.25f, 1f);
        }
    }

    private void Update()
    {
        if (Time.time >= expiresAt)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        switch (faction)
        {
            case ProjectileFaction.Player:
                if (other.TryGetComponent(out IDamageable target) && target.IsAlive)
                {
                    target.TakeDamage(Damage);
                    Destroy(gameObject);
                    return;
                }
                break;

            case ProjectileFaction.Enemy:
                if (other.TryGetComponent(out PlayerVitals player) && player.Health > 0)
                {
                    for (int hit = 0; hit < Damage; hit++)
                        player.TakeDamage();
                    Destroy(gameObject);
                    return;
                }
                break;
        }

        if ((blockingLayers.value & (1 << other.gameObject.layer)) != 0)
            Destroy(gameObject);
    }
}
