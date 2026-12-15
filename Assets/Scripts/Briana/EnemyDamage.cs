using UnityEngine;

// Define el movimiento que pueden especializar los enemigos que dañan al jugador. Responsable: Briana Chang.
[RequireComponent(typeof(Collider2D))]
public class EnemyDamage : MonoBehaviour
{
    private bool defeated;

    private void FixedUpdate() => Move();

    public void Defeat()
    {
        if (defeated)
            return;

        defeated = true;
        GetComponent<Collider2D>().enabled = false;
        GameManager.Instance.DefeatEnemy();
        Destroy(gameObject);
    }

    protected virtual void Move()
    {
    }
}
