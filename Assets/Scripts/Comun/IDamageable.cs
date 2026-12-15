// Propósito: Define el contrato común para entidades que pueden recibir daño en cualquier escena. | Autor: Saskia
public interface IDamageable
{
    bool IsAlive { get; }
    void TakeDamage(int amount);
}
