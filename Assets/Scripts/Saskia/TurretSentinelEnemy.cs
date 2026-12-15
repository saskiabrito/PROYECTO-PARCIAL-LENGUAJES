using System.Collections;
using UnityEngine;

// Propósito: Enemigo centinela que escanea, carga y dispara proyectiles de energía con corrutinas. | Autor: Saskia
public sealed class TurretSentinelEnemy : EnemyBase
{
    public enum SentinelState
    {
        Scanning,
        Charging,
        Firing,
        Stunned,
        Defeated
    }

    [SerializeField] private EnergyProjectile projectilePrefab;
    [SerializeField] private Transform fireOrigin;
    [SerializeField] private float attackRange = 8.5f;
    [SerializeField] private float chargeTime = 0.7f;
    [SerializeField] private float fireCooldown = 1.4f;
    [SerializeField] private float stunDuration = 0.8f;

    private SentinelState currentState = SentinelState.Scanning;
    private Coroutine cycleCoroutine;
    private Vector2 lockedDirection = Vector2.left;

    public float AttackRange
    {
        get => attackRange;
        set => attackRange = Mathf.Max(1.5f, value);
    }

    public float ChargeTime
    {
        get => chargeTime;
        set => chargeTime = Mathf.Clamp(value, 0.2f, 3f);
    }

    public float FireCooldown
    {
        get => fireCooldown;
        set => fireCooldown = Mathf.Clamp(value, 0.3f, 5f);
    }

    public float StunDuration
    {
        get => stunDuration;
        set => stunDuration = Mathf.Clamp(value, 0.2f, 3f);
    }

    public SentinelState CurrentState => currentState;

    protected override void Awake()
    {
        base.Awake();
        AttackRange = attackRange;
        ChargeTime = chargeTime;
        FireCooldown = fireCooldown;
        StunDuration = stunDuration;
    }

    protected override void InitializeEnemy()
    {
        currentState = SentinelState.Scanning;
    }

    protected override void UpdateBehavior()
    {
        switch (currentState)
        {
            case SentinelState.Scanning:
                EvaluateTarget();
                break;
            case SentinelState.Charging:
            case SentinelState.Firing:
            case SentinelState.Stunned:
            case SentinelState.Defeated:
                break;
        }
    }

    protected override void OnDamaged()
    {
        if (!IsAlive)
            return;

        if (cycleCoroutine != null)
            StopCoroutine(cycleCoroutine);

        cycleCoroutine = StartCoroutine(StunRecoveryRoutine());
    }

    protected override void OnDefeated()
    {
        currentState = SentinelState.Defeated;
        if (cycleCoroutine != null)
            StopCoroutine(cycleCoroutine);

        base.OnDefeated();
    }

    private void EvaluateTarget()
    {
        if (!PlayerTarget)
            return;

        Vector2 delta = PlayerTarget.position - transform.position;
        if (delta.magnitude > AttackRange)
            return;

        lockedDirection = delta.normalized;
        EnemySprite.flipX = lockedDirection.x < 0f;

        if (cycleCoroutine != null)
            StopCoroutine(cycleCoroutine);
        cycleCoroutine = StartCoroutine(ChargeAndFireRoutine());
    }

    private IEnumerator ChargeAndFireRoutine()
    {
        currentState = SentinelState.Charging;
        EnemySprite.color = new Color(1f, 0.85f, 0.35f, 1f);
        yield return new WaitForSeconds(ChargeTime);

        if (!IsAlive)
            yield break;

        currentState = SentinelState.Firing;
        EnemySprite.color = Color.white;
        SpawnProjectile();

        yield return new WaitForSeconds(FireCooldown);
        if (IsAlive)
            currentState = SentinelState.Scanning;

        cycleCoroutine = null;
    }

    private IEnumerator StunRecoveryRoutine()
    {
        currentState = SentinelState.Stunned;
        yield return new WaitForSeconds(StunDuration);

        if (IsAlive)
        {
            EnemySprite.color = Color.white;
            currentState = SentinelState.Scanning;
        }

        cycleCoroutine = null;
    }

    private void SpawnProjectile()
    {
        if (!projectilePrefab)
            return;

        Vector3 spawnPos = fireOrigin ? fireOrigin.position : transform.position;
        EnergyProjectile projectile = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        projectile.Launch(lockedDirection, EnergyProjectile.ProjectileFaction.Enemy);
    }
}
