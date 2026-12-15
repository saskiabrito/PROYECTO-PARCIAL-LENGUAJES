using UnityEngine;

// Propósito: Palanca rúnica que cambia de estado al activarse y desbloquea barreras vinculadas. | Autor: Saskia
[RequireComponent(typeof(SpriteRenderer))]
public sealed class LeverMechanism : InteractableBase
{
    [SerializeField] private Sprite inactiveSprite;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private bool singleUse = true;
    [SerializeField] private int activationScore = 5;

    private SpriteRenderer spriteRenderer;
    private bool scoreGranted;

    public bool SingleUse
    {
        get => singleUse;
        set => singleUse = value;
    }

    public int ActivationScore
    {
        get => activationScore;
        set => activationScore = Mathf.Max(0, value);
    }

    protected override void Awake()
    {
        base.Awake();
        ActivationScore = activationScore;
        spriteRenderer = GetComponent<SpriteRenderer>();
        ApplyVisual(false);
    }

    protected override bool CanInteract()
    {
        if (!base.CanInteract())
            return false;

        return !(singleUse && IsActive);
    }

    protected override void ExecuteInteraction()
    {
        MechanismState targetState = IsActive ? MechanismState.Inactive : MechanismState.Active;
        SetState(targetState);
    }

    protected override void OnEnterActive()
    {
        ApplyVisual(true);
        if (!scoreGranted && ActivationScore > 0)
        {
            scoreGranted = true;
            GameManager.Instance.AddScore(ActivationScore);
        }
    }

    protected override void OnEnterInactive()
    {
        ApplyVisual(false);
    }

    private void ApplyVisual(bool active)
    {
        if (!spriteRenderer)
            return;

        if (active && activeSprite)
            spriteRenderer.sprite = activeSprite;
        else if (!active && inactiveSprite)
            spriteRenderer.sprite = inactiveSprite;

        spriteRenderer.color = active ? new Color(0.55f, 1f, 0.7f, 1f) : Color.white;
    }
}
