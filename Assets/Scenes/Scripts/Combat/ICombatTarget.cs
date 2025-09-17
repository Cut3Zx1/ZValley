using UnityEngine;

public interface ICombatTarget
{
    bool IsAlive { get; }
    bool IsDead { get; }
    Vector3 Position { get; }
    int MaxHealth { get; }
    int CurrentHealth { get; }
    
    void TakeDamage(int damage, ICombatTarget attacker = null);
    void Die();
}

public enum CombatTargetType
{
    Worker,
    Defender, 
    Enemy,
    Wall,
    Building
}