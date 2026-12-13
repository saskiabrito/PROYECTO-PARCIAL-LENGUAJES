using UnityEngine;

// Define el movimiento que pueden especializar los enemigos que dañan al jugador. Responsable: Briana Chang.
[RequireComponent(typeof(Collider2D))]
public class EnemyDamage : MonoBehaviour
{
    private void FixedUpdate() => Move();

    protected virtual void Move()
    {
    }
}
