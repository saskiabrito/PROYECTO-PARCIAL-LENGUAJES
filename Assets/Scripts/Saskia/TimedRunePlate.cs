using System.Collections;
using UnityEngine;

// Propósito: Placa de presión temporizada que permanece activa por unos segundos mediante una corrutina. | Autor: Saskia
[RequireComponent(typeof(SpriteRenderer))]
public sealed class TimedRunePlate : InteractableBase
{
    [SerializeField] private float activeDuration = 6f;
    [SerializeField] private float warningThreshold = 2f;
    [SerializeField] private Sprite inactiveSprite;
    [SerializeField] private Sprite activeSprite;

    private SpriteRenderer spriteRenderer;
    private Coroutine timerCoroutine;

    public float ActiveDuration
    {
        get => activeDuration;
        set => activeDuration = Mathf.Clamp(value, 1f, 30f);
    }

    public float WarningThreshold
    {
        get => warningThreshold;
        set => warningThreshold = Mathf.Clamp(value, 0.5f, ActiveDuration);
    }

    protected override void Awake()
    {
        base.Awake();
        RequireKeyPress = false;
        ActiveDuration = activeDuration;
        WarningThreshold = warningThreshold;
        spriteRenderer = GetComponent<SpriteRenderer>();
        ApplyVisual(false, Color.white);
    }

    protected override void ExecuteInteraction()
    {
        if (timerCoroutine != null)
            StopCoroutine(timerCoroutine);

        SetState(MechanismState.Active);
        timerCoroutine = StartCoroutine(CountdownRoutine());
    }

    protected override void OnEnterActive()
    {
        ApplyVisual(true, new Color(0.45f, 0.95f, 1f, 1f));
    }

    protected override void OnEnterInactive()
    {
        ApplyVisual(false, Color.white);
    }

    private IEnumerator CountdownRoutine()
    {
        float remaining = ActiveDuration;
        while (remaining > 0f)
        {
            if (remaining <= WarningThreshold)
            {
                bool blink = Mathf.FloorToInt(remaining * 6f) % 2 == 0;
                Color tint = blink ? new Color(1f, 0.8f, 0.3f, 1f) : new Color(0.45f, 0.95f, 1f, 1f);
                ApplyVisual(true, tint);
            }

            remaining -= Time.deltaTime;
            yield return null;
        }

        SetState(MechanismState.Inactive);
        timerCoroutine = null;
    }

    private void ApplyVisual(bool active, Color tint)
    {
        if (!spriteRenderer)
            return;

        if (active && activeSprite)
            spriteRenderer.sprite = activeSprite;
        else if (!active && inactiveSprite)
            spriteRenderer.sprite = inactiveSprite;

        spriteRenderer.color = tint;
    }
}
