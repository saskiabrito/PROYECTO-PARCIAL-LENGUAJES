using UnityEngine;

// Sigue horizontalmente al jugador dentro de los límites del nivel. Responsable: Briana Chang.
public sealed class LevelCamera : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float rightEdge = 601f;

    private void LateUpdate()
    {
        Vector3 current = transform.position;
        current.x = Mathf.Clamp(player.position.x + 2f, 0f, rightEdge);
        transform.position = current;
    }
}
