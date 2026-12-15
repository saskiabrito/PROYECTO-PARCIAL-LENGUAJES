using System;
using UnityEngine;

// Propósito: Define la clase base polimórfica y con máquina de estados para los mecanismos de la Escena 2. | Autor: Saskia
[RequireComponent(typeof(Collider2D))]
public abstract class InteractableBase : MonoBehaviour
{
    public enum MechanismState
    {
        Inactive,
        Charging,
        Active,
        Locked
    }

    [SerializeField] private bool requireKeyPress = true;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private GameObject promptIndicator;
    [SerializeField] private AudioClip interactSound;

    private MechanismState currentState = MechanismState.Inactive;
    private bool playerInRange;

    public bool RequireKeyPress
    {
        get => requireKeyPress;
        set => requireKeyPress = value;
    }

    public KeyCode InteractKey
    {
        get => interactKey;
        set => interactKey = value;
    }

    public MechanismState CurrentState => currentState;
    public bool IsActive => currentState == MechanismState.Active;
    protected bool PlayerInRange => playerInRange;

    public event Action<InteractableBase> StateChanged;

    protected virtual void Awake()
    {
        UpdatePromptVisibility(false);
    }

    protected virtual void Update()
    {
        if (!playerInRange || !requireKeyPress || Time.timeScale == 0f)
            return;

        if (Input.GetKeyDown(interactKey))
            TryInteract();
    }

    public bool TryInteract()
    {
        if (!CanInteract())
            return false;

        ExecuteInteraction();
        PlayInteractSound();
        return true;
    }

    protected void SetState(MechanismState nextState)
    {
        if (currentState == nextState)
            return;

        currentState = nextState;
        switch (currentState)
        {
            case MechanismState.Inactive:
                OnEnterInactive();
                break;
            case MechanismState.Charging:
                OnEnterCharging();
                break;
            case MechanismState.Active:
                OnEnterActive();
                break;
            case MechanismState.Locked:
                OnEnterLocked();
                break;
        }

        StateChanged?.Invoke(this);
    }

    protected virtual bool CanInteract() => currentState != MechanismState.Locked;

    protected abstract void ExecuteInteraction();

    protected virtual void OnEnterInactive()
    {
    }

    protected virtual void OnEnterCharging()
    {
    }

    protected virtual void OnEnterActive()
    {
    }

    protected virtual void OnEnterLocked()
    {
    }

    private void UpdatePromptVisibility(bool visible)
    {
        if (promptIndicator)
            promptIndicator.SetActive(visible);
    }

    private void PlayInteractSound()
    {
        if (!interactSound)
            return;

        Vector3 soundPos = transform.position;
        Camera mainCamera = Camera.main;
        if (mainCamera)
            soundPos.z = mainCamera.transform.position.z;

        AudioSource.PlayClipAtPoint(interactSound, soundPos, 0.7f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out PlayerVitals player) || player.Health <= 0)
            return;

        playerInRange = true;
        UpdatePromptVisibility(requireKeyPress && CanInteract());

        if (!requireKeyPress)
            TryInteract();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.TryGetComponent(out PlayerVitals _))
            return;

        playerInRange = false;
        UpdatePromptVisibility(false);
    }
}
