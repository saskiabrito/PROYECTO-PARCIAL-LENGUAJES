using System.Collections;
using UnityEngine;

// Patrulla un tramo y espera brevemente antes de darse la vuelta. Responsable: Briana Chang.
[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public sealed class PatrolEnemy : EnemyDamage
{
    private enum State { Walking, Turning }

    [SerializeField] private float distance = 2f;
    [SerializeField] private float speed = 1.8f;
    private Rigidbody2D body;
    private SpriteRenderer sprite;
    private float startX;
    private int direction = 1;
    private State state;

    public float Distance
    {
        get => distance;
        set => distance = Mathf.Max(0.25f, value);
    }

    private void Awake()
    {
        Distance = distance;
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        startX = body.position.x;
    }

    protected override void Move()
    {
        switch (state)
        {
            case State.Walking:
                float limit = startX + direction * Distance;
                float nextX = Mathf.MoveTowards(body.position.x, limit, speed * Time.fixedDeltaTime);
                body.MovePosition(new Vector2(nextX, body.position.y));
                if (Mathf.Approximately(nextX, limit))
                    StartCoroutine(Turn());
                break;
            case State.Turning:
                break;
        }
    }

    private IEnumerator Turn()
    {
        state = State.Turning;
        yield return new WaitForSeconds(0.25f);
        direction = -direction;
        sprite.flipX = direction < 0;
        state = State.Walking;
    }
}
