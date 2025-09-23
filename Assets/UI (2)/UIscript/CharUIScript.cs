using UnityEngine;

public class CharUIScript : MonoBehaviour
{
    // Gọi hàm này để set vai trò cho dân
    public void SetRoles(int miners, int hunters)
    {
        // Reset vai trò
        while (PeopleSystem.I.GetWorkers() > 0)
            PeopleSystem.I.RemoveWorker();
        while (PeopleSystem.I.GetDefenders() > 0)
            PeopleSystem.I.RemoveDefender();

        // Thêm vai trò mới
        for (int i = 0; i < miners; i++)
            PeopleSystem.I.AddWorker();
        for (int i = 0; i < hunters; i++)
            PeopleSystem.I.AddDefender();
    }
    // Tăng số thợ mỏ
    public void AddMiner()
    {
        if (PeopleSystem.I != null)
            PeopleSystem.I.AddWorker();
    }

    // Giảm số thợ mỏ
    public void RemoveMiner()
    {
        if (PeopleSystem.I != null && PeopleSystem.I.GetWorkers() > 0)
            PeopleSystem.I.RemoveWorker();
    }

    // Tăng số thợ săn
    public void AddHunter()
    {
        if (PeopleSystem.I != null)
            PeopleSystem.I.AddDefender();
    }

    // Giảm số thợ săn
    public void RemoveHunter()
    {
        if (PeopleSystem.I != null && PeopleSystem.I.GetDefenders() > 0)
            PeopleSystem.I.RemoveDefender();
    }
}
