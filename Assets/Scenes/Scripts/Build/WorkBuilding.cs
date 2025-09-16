using UnityEngine;
using System.Collections;

public class WorkBuilding : MonoBehaviour
{
    public int workersNeeded = 1;
    public float produceEvery = 1f;

    bool running;
    Coroutine job;

    void OnEnable() { TryStart(); }
    void OnDisable() { StopJob(); }

    void TryStart()
    {
        if (running) return;
        if (PeopleSystem.I && PeopleSystem.I.TryUseIdle(workersNeeded))
        {
            running = true;
            job = StartCoroutine(WorkLoop());
        }
    }

    IEnumerator WorkLoop()
    {
        while (running)
        {
            // TODO: sinh tài nguyên ở đây
            yield return new WaitForSeconds(produceEvery);
        }
    }

    void StopJob()
    {
        if (!running) return;
        running = false;
        if (job != null) StopCoroutine(job);
        if (PeopleSystem.I) PeopleSystem.I.ReleaseIdle(workersNeeded);
    }
}
