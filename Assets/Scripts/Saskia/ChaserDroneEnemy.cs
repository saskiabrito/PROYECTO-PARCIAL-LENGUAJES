using System.Collections;
using UnityEngine;

// Propósito: Enemigo dron que patrulla, persigue y embiste al jugador mediante una máquina de estados. | Autor: Saskia
[RequireComponent(typeof(Rigidbody2D))]
public sealed class ChaserDroneEnemy : EnemyBase
{
    public enum DroneState
    {
        Patrolling,
        Chasing,
        Attacking,
        Cooldown,
        Defeated
    }

    [SerializeField] private float patrolDistance = 3f;
    [SerializeField] private float detectionRange = 6.5f;
    [SerializeField] private float attackRange = 2.2f;
    [SerializeField] private float dashSpeedMultiplier = 1.9f;
    [SerializeField] private float cooldownDuration = 0.75f;

    private Rigidbody2D body;
    private Vector2 spawnPosition;
    private int patrolDirection = 1;
    private DroneState currentState = DroneState.Patrolling;
    private Vector2 dashTarget;
    private Coroutine stateCoroutine;

    public float PatrolDistance
    {
        get => patrolDistance;
        set => patrolDistance = Mathf.Max(0.5f, value);
    }

    public float DetectionRange
    {
        get => detectionRange;
        set => detectionRange = Mathf.Max(1f, value);
    }

    public float AttackRange
    {
        get => attackRange;
        set => attackRange = Mathf.Clamp(value, 0.5f, DetectionRange);
    }

    public float DashSpeedMultiplier
    {
        get => dashSpeedMultiplier;
        set => dashSpeedMultiplier = Mathf.Clamp(value, 1.1f, 3.5f);
    }

    public float CooldownDuration
    {
        get => cooldownDuration;
        set => cooldownDuration = Mathf.Clamp(value, 0.2f, 3f);
    }

    public DroneState CurrentState => currentState;

    protected override void Awake()
    {
        base.Awake();
        PatrolDistance = patrolDistance;
        DetectionRange = detectionRange;
        AttackRange = attackRange;
        DashSpeedMultiplier = dashSpeedMultiplier;
        CooldownDuration = cooldownDuration;
        body = GetComponent<Rigidbody2D>();
    }

    protected override void InitializeEnemy()
    {
        spawnPosition = body.position;
        currentState = DroneState.Patrolling;
    }

    protected override void UpdateBehavior()
    {
        switch (currentState)
        {
            case DroneState.Patrolling:
                HandlePatrol();
                break;
            case DroneState.Chasing:
                HandleChase();
                break;
            case DroneState.Attacking:
                HandleAttackDash();
                break;
            case DroneState.Cooldown:
            case DroneState.Defeated:
                break;
        }
    }

    protected override void OnDefeated()
    {
        currentState = DroneState.Defeated;
        if (stateCoroutine != null)
            StopCoroutine(stateCoroutine);

        base.OnDefeated();
    }

    private void HandlePatrol()
    {
        float targetX = spawnPosition.x + patrolDirection * PatrolDistance;
        Vector2 target = new Vector2(targetX, spawnPosition.y);
        MoveTowardsPoint(target, MoveSpeed);

        if (Mathf.Abs(body.position.x - targetX) <= 0.05f)
            patrolDirection = -patrolDirection;

        if (IsPlayerWithin(DetectionRange))
            currentState = DroneState.Chasing;
    }

    private void HandleChase()
    {
        if (!IsPlayerWithin(DetectionRange * 1.25f))
        {
            currentState = DroneState.Patrolling;
            return;
        }

        Vector2 playerPos = PlayerTarget.position;
        MoveTowardsPoint(playerPos, MoveSpeed * 1.25f);

        if (Vector2.Distance(body.position, playerPos) <= AttackRange)
        {
            dashTarget = playerPos;
            currentState = DroneState.Attacking;
        }
    }

    private void HandleAttackDash()
    {
        MoveTowardsPoint(dashTarget, MoveSpeed * DashSpeedMultiplier);

        if (Vector2.Distance(body.position, dashTarget) <= 0.12f)
        {
            if (stateCoroutine != null)
                StopCoroutine(stateCoroutine);
            stateCoroutine = StartCoroutine(AttackCooldownRoutine());
        }
    }

    private IEnumerator AttackCooldownRoutine()
    {
        currentState = DroneState.Cooldown;
        yield return new WaitForSeconds(CooldownDuration);

        if (IsAlive)
            currentState = IsPlayerWithin(DetectionRange) ? DroneState.Chasing : DroneState.Patrolling;

        stateCoroutine = null;
    }

    private void MoveTowardsPoint(Vector2 target, float speed)
    {
        Vector2 next = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
        if (!Mathf.Approximately(next.x, body.position.x))
            EnemySprite.flipX = next.x < body.position.x;

        body.MovePosition(next);
    }

    private bool IsPlayerWithin(float range)
    {
        return PlayerTarget && Vector2.Distance(body.position, PlayerTarget.position) <= range;
    }
}
