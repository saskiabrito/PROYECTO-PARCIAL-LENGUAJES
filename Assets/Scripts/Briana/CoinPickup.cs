using UnityEngine;

[RequireComponent(typeof(Collider2D))]
// Aplica una moneda al puntaje y reproduce su sonido. Responsable: Briana Chang.
public class CoinPickup : MonoBehaviour, IRecolectable
{
    [SerializeField] private AudioClip collectSound;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerVitals player) && player.Health > 0)
            Collect(GameManager.Instance);
    }

    public void Collect(GameManager manager)
    {
        if (collected)
            return;

        collected = true;
        manager.CollectCoin();
        if (collectSound)
        {
            Vector3 position = transform.position;
            Camera camera = Camera.main;
            if (camera)
                position.z = camera.transform.position.z;

            AudioSource.PlayClipAtPoint(collectSound, position, 0.7f);
        }

        Destroy(gameObject);
    }
}
