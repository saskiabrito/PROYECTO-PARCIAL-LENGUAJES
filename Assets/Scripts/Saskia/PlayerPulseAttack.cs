using System.Collections;
using UnityEngine;

// Propósito: Permite al jugador disparar pulsos de energía con enfriamiento controlado por corrutina. | Autor: Saskia
[RequireComponent(typeof(SpriteRenderer))]
public sealed class PlayerPulseAttack : MonoBehaviour
{
    [SerializeField] private EnergyProjectile projectilePrefab;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private float attackCooldown = 0.35f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shootSound;

    private SpriteRenderer spriteRenderer;
    private PlayerVitals vitals;
    private bool canAttack = true;
    private Coroutine cooldownCoroutine;

    public float AttackCooldown
    {
        get => attackCooldown;
        set => attackCooldown = Mathf.Clamp(value, 0.1f, 2f);
    }

    private void Awake()
    {
        AttackCooldown = attackCooldown;
        spriteRenderer = GetComponent<SpriteRenderer>();
        vitals = GetComponent<PlayerVitals>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f || !canAttack)
            return;

        if (vitals && vitals.Health <= 0)
            return;

        if (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0))
            FirePulse();
    }

    private void FirePulse()
    {
        if (!projectilePrefab)
            return;

        Vector2 direction = spriteRenderer.flipX ? Vector2.left : Vector2.right;
        Vector3 spawnPos = muzzlePoint
            ? muzzlePoint.position
            : transform.position + (Vector3)(direction * 0.6f);

        EnergyProjectile projectile = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        projectile.Launch(direction, EnergyProjectile.ProjectileFaction.Player);

        if (audioSource && shootSound)
            audioSource.PlayOneShot(shootSound, 0.7f);

        if (cooldownCoroutine != null)
            StopCoroutine(cooldownCoroutine);
        cooldownCoroutine = StartCoroutine(AttackCooldownRoutine());
    }

    private IEnumerator AttackCooldownRoutine()
    {
        canAttack = false;
        yield return new WaitForSeconds(AttackCooldown);
        canAttack = true;
        cooldownCoroutine = null;
    }
}
