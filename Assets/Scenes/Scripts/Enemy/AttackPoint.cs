using UnityEngine;

public class AttackPoint : MonoBehaviour
{
    private EnemyController reservedBy;

    public bool IsAvailable => reservedBy == null;

    public void Reserve(EnemyController enemy)
    {
        reservedBy = enemy;
    }

    public void Release(EnemyController enemy)
    {
        if (reservedBy == enemy)
        {
            reservedBy = null;
        }
    }
}
