using UnityEngine;

/// <summary>
/// Interface for objects that can take damage.
/// Used for consistent damage handling across player and enemies.
/// </summary>
public interface IDamageable
{
    void TakeDamage(float damage);
}
