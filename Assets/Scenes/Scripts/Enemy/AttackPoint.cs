using UnityEngine;

public class AttackPoint : MonoBehaviour
{
    private EnemyController reservedBy;
    private Defender defender;

    public bool IsAvailable => reservedBy == null && defender == null;

    public void Reserve(EnemyController enemy)
    {
        reservedBy = enemy;
    }

    public void Release(EnemyController enemy)
    {
        if (reservedBy == enemy) reservedBy = null;
    }

    public void AssignDefender(Defender def)
    {
        defender = def;
    }

    public void ClearDefender()
    {
        defender = null;
    }
}
