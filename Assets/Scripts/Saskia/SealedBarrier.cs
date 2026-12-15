using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Propósito: Abre o cierra una barrera cuando todos sus mecanismos vinculados están activos. | Autor: Saskia
[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public sealed class SealedBarrier : MonoBehaviour
{
    [SerializeField] private List<InteractableBase> linkedMechanisms = new List<InteractableBase>();
    [SerializeField] private float openOffsetY = 2.5f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private bool stayOpenOnceUnlocked = true;

    private Collider2D barrierCollider;
    private SpriteRenderer spriteRenderer;
    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isUnlocked;

    public float OpenOffsetY
    {
        get => openOffsetY;
        set => openOffsetY = Mathf.Clamp(value, -15f, 15f);
    }

    public float MoveSpeed
    {
        get => moveSpeed;
        set => moveSpeed = Mathf.Clamp(value, 0.5f, 20f);
    }

    public bool IsUnlocked => isUnlocked;

    private void Awake()
    {
        OpenOffsetY = openOffsetY;
        MoveSpeed = moveSpeed;
        barrierCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        closedPosition = transform.position;
        openPosition = closedPosition + Vector3.up * OpenOffsetY;
    }

    private void OnEnable()
    {
        foreach (InteractableBase mechanism in linkedMechanisms)
        {
            if (mechanism)
                mechanism.StateChanged += HandleMechanismChanged;
        }

        EvaluateMechanisms();
    }

    private void OnDisable()
    {
        foreach (InteractableBase mechanism in linkedMechanisms)
        {
            if (mechanism)
                mechanism.StateChanged -= HandleMechanismChanged;
        }
    }

    private void Update()
    {
        Vector3 target = isUnlocked ? openPosition : closedPosition;
        transform.position = Vector3.MoveTowards(transform.position, target, MoveSpeed * Time.deltaTime);
    }

    public void ForceOpen()
    {
        SetUnlocked(true);
    }

    public void ForceClose()
    {
        isUnlocked = false;
        ApplyBarrierState(false);
    }

    private void HandleMechanismChanged(InteractableBase _)
    {
        EvaluateMechanisms();
    }

    private void EvaluateMechanisms()
    {
        if (stayOpenOnceUnlocked && isUnlocked)
            return;

        if (linkedMechanisms == null || linkedMechanisms.Count == 0)
            return;

        bool allActive = linkedMechanisms.All(mechanism => mechanism != null && mechanism.IsActive);
        SetUnlocked(allActive);
    }

    private void SetUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;
        ApplyBarrierState(unlocked);
    }

    private void ApplyBarrierState(bool unlocked)
    {
        if (barrierCollider)
            barrierCollider.enabled = !unlocked;

        if (spriteRenderer)
            spriteRenderer.color = unlocked ? new Color(0.55f, 1f, 0.7f, 0.45f) : Color.white;
    }
}
