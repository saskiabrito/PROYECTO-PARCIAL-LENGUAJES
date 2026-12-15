using UnityEngine;

// Propósito: Objeto coleccionable de la Escena 2 que registra reliquias y puntaje en el inventario global. | Autor: Saskia
[RequireComponent(typeof(Collider2D))]
public sealed class RelicPickup : MonoBehaviour, IRecolectable
{
    [SerializeField] private string itemId = "reliquia_templo";
    [SerializeField] private string displayName = "Reliquia del Templo";
    [SerializeField] private string category = "Reliquia";
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private AudioClip collectSound;

    private bool collected;

    public string ItemId
    {
        get => itemId;
        set => itemId = string.IsNullOrWhiteSpace(value) ? "reliquia" : value.Trim();
    }

    public string DisplayName
    {
        get => displayName;
        set => displayName = string.IsNullOrWhiteSpace(value) ? "Reliquia" : value.Trim();
    }

    public string Category
    {
        get => category;
        set => category = string.IsNullOrWhiteSpace(value) ? "Reliquia" : value.Trim();
    }

    public int ScoreValue
    {
        get => scoreValue;
        set => scoreValue = Mathf.Max(1, value);
    }

    private void Awake()
    {
        ItemId = itemId;
        DisplayName = displayName;
        Category = category;
        ScoreValue = scoreValue;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerVitals player) && player.Health > 0)
            Collect(GameManager.Instance);
    }

    public void Collect(GameManager manager)
    {
        if (collected || !manager)
            return;

        collected = true;
        manager.RegisterInventoryItem(ItemId, DisplayName, Category, ScoreValue, 1);

        if (collectSound)
        {
            Vector3 soundPos = transform.position;
            Camera mainCamera = Camera.main;
            if (mainCamera)
                soundPos.z = mainCamera.transform.position.z;

            AudioSource.PlayClipAtPoint(collectSound, soundPos, 0.8f);
        }

        Destroy(gameObject);
    }
}
