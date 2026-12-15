using System.Collections;
using UnityEngine;

// Propósito: Define la clase base polimórfica y encapsulada para los enemigos de la Escena 2. | Autor: Saskia
[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public abstract class EnemyBase : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private int scoreOnDefeat = 5;
    [SerializeField] private float moveSpeed = 2.4f;
    [SerializeField] private float flashDuration = 0.12f;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private Transform playerTarget;

    private int currentHealth;
    private bool isDefeated;
    private SpriteRenderer spriteRenderer;
    private Coroutine flashCoroutine;
    private Color baseColor = Color.white;

    public int MaxHealth
    {
        get => maxHealth;
        set => maxHealth = Mathf.Max(1, value);
    }

    public int CurrentHealth
    {
        get => currentHealth;
        protected set => currentHealth = Mathf.Clamp(value, 0, MaxHealth);
    }

    public int ContactDamage
    {
        get => contactDamage;
        set => contactDamage = Mathf.Max(1, value);
    }

    public int ScoreOnDefeat
    {
        get => scoreOnDefeat;
        set => scoreOnDefeat = Mathf.Max(0, value);
    }

    public float MoveSpeed
    {
        get => moveSpeed;
        set => moveSpeed = Mathf.Max(0.1f, value);
    }

    public float FlashDuration
    {
        get => flashDuration;
        set => flashDuration = Mathf.Clamp(value, 0.03f, 0.5f);
    }

    public bool IsAlive => !isDefeated && CurrentHealth > 0;

    protected SpriteRenderer EnemySprite => spriteRenderer;

    protected Transform PlayerTarget
    {
        get => playerTarget;
        set => playerTarget = value;
    }

    protected virtual void Awake()
    {
        MaxHealth = maxHealth;
        ContactDamage = contactDamage;
        ScoreOnDefeat = scoreOnDefeat;
        MoveSpeed = moveSpeed;
        FlashDuration = flashDuration;

        CurrentHealth = MaxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
    }

    protected virtual void Start()
    {
        if (!playerTarget)
        {
            PlayerVitals foundPlayer = FindAnyObjectByType<PlayerVitals>();
            if (foundPlayer)
                playerTarget = foundPlayer.transform;
        }

        InitializeEnemy();
    }

    protected virtual void FixedUpdate()
    {
        if (!IsAlive)
            return;

        UpdateBehavior();
    }

    public void AssignTarget(Transform target)
    {
        if (target)
            playerTarget = target;
    }

    public virtual void TakeDamage(int amount)
    {
        if (!IsAlive || amount <= 0)
            return;

        CurrentHealth -= amount;
        PlayHitSound();
        TriggerDamageFlash();
        OnDamaged();

        if (CurrentHealth <= 0)
            Defeat();
    }

    protected virtual void InitializeEnemy()
    {
    }

    protected abstract void UpdateBehavior();

    protected virtual void OnDamaged()
    {
    }

    protected virtual void OnDefeated()
    {
        if (ScoreOnDefeat > 0)
            GameManager.Instance.AddScore(ScoreOnDefeat);

        Destroy(gameObject);
    }

    protected virtual void HandlePlayerContact(PlayerVitals player)
    {
        for (int hit = 0; hit < ContactDamage; hit++)
            player.TakeDamage();
    }

    private void Defeat()
    {
        if (isDefeated)
            return;

        isDefeated = true;
        OnDefeated();
    }

    private void TriggerDamageFlash()
    {
        if (!gameObject.activeInHierarchy || !spriteRenderer)
            return;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(DamageFlashRoutine());
    }

    private IEnumerator DamageFlashRoutine()
    {
        spriteRenderer.color = new Color(1f, 0.35f, 0.35f, 1f);
        yield return new WaitForSeconds(FlashDuration);
        if (spriteRenderer)
            spriteRenderer.color = baseColor;
        flashCoroutine = null;
    }

    private void PlayHitSound()
    {
        if (!hitSound)
            return;

        Vector3 soundPos = transform.position;
        Camera mainCamera = Camera.main;
        if (mainCamera)
            soundPos.z = mainCamera.transform.position.z;

        AudioSource.PlayClipAtPoint(hitSound, soundPos, 0.7f);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!IsAlive)
            return;

        if (other.TryGetComponent(out PlayerVitals player) && player.Health > 0)
            HandlePlayerContact(player);
    }
}
