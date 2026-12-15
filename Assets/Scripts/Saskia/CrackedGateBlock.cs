using System.Collections;
using UnityEngine;

// Propósito: Bloque destructible que implementa IDamageable para abrir atajos o secretos en la Escena 2. | Autor: Saskia
[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public sealed class CrackedGateBlock : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 2;
    [SerializeField] private int breakScore = 5;
    [SerializeField] private AudioClip breakSound;

    private int currentHealth;
    private SpriteRenderer spriteRenderer;
    private Color baseColor = Color.white;
    private Coroutine flashCoroutine;

    public int MaxHealth
    {
        get => maxHealth;
        set => maxHealth = Mathf.Max(1, value);
    }

    public int BreakScore
    {
        get => breakScore;
        set => breakScore = Mathf.Max(0, value);
    }

    public bool IsAlive => currentHealth > 0;

    private void Awake()
    {
        MaxHealth = maxHealth;
        BreakScore = breakScore;
        currentHealth = MaxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
    }

    public void TakeDamage(int amount)
    {
        if (!IsAlive || amount <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        if (currentHealth == 0)
        {
            if (BreakScore > 0)
                GameManager.Instance.AddScore(BreakScore);

            PlayBreakSound();
            Destroy(gameObject);
            return;
        }

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(HitFlashRoutine());
    }

    private IEnumerator HitFlashRoutine()
    {
        spriteRenderer.color = new Color(1f, 0.5f, 0.3f, 1f);
        yield return new WaitForSeconds(0.1f);
        if (spriteRenderer)
            spriteRenderer.color = baseColor;
        flashCoroutine = null;
    }

    private void PlayBreakSound()
    {
        if (!breakSound)
            return;

        Vector3 soundPos = transform.position;
        Camera mainCamera = Camera.main;
        if (mainCamera)
            soundPos.z = mainCamera.transform.position.z;

        AudioSource.PlayClipAtPoint(breakSound, soundPos, 0.7f);
    }
}
