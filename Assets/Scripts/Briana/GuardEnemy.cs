using UnityEngine;

// Avanza hacia el jugador cercano dentro de su tramo y regresa cuando se aleja. Responsable: Briana Chang.
[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public sealed class GuardEnemy : EnemyDamage
{
    [SerializeField] private Transform player;
    [SerializeField] private float distance = 2f;
    private Rigidbody2D body;
    private SpriteRenderer sprite;
    private float startX;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        startX = body.position.x;
    }

    protected override void Move()
    {
        float target = startX;
        if (player && Mathf.Abs(player.position.x - startX) <= distance + 1f &&
            Mathf.Abs(player.position.y - body.position.y) < 1.5f)
            target = Mathf.Clamp(player.position.x, startX - distance, startX + distance);

        float nextX = Mathf.MoveTowards(body.position.x, target, 2.7f * Time.fixedDeltaTime);
        if (!Mathf.Approximately(nextX, body.position.x))
            sprite.flipX = nextX < body.position.x;
        body.MovePosition(new Vector2(nextX, body.position.y));
    }
}
