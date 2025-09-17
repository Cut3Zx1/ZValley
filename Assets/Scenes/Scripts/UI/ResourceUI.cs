using System.Text;
using TMPro;
using UnityEngine;

public class ResourceUI : MonoBehaviour
{
    [Header("Refs")]
    public ResourceSystem resource;
    public TextMeshProUGUI text;
    public ResourceTypeSO[] Watch;

    [Header("People (optional)")]
    public PeopleSystem people;
    public bool showPeople = true;

    void Awake()
    {
        if (!resource) resource = FindObjectOfType<ResourceSystem>();
        if (!people) people = FindObjectOfType<PeopleSystem>();
    }

    void OnEnable()
    {
        if (resource) resource.OnChanged += Redraw;
        if (people) people.OnChanged += Redraw;
        Redraw();
    }

    void OnDisable()
    {
        if (resource) resource.OnChanged -= Redraw;
        if (people) people.OnChanged -= Redraw;
    }

    void Redraw()
    {
        if (!text || !resource) 
        {
            Debug.LogWarning($"[ResourceUI] Cannot redraw - Text: {text != null}, Resource: {resource != null}");
            return;
        }

        var sb = new StringBuilder();
        Debug.Log("[ResourceUI] Redraw called!");

        // ============== In ra tài nguyên ==============
        for (int i = 0; i < Watch.Length; i++)
        {
            var t = Watch[i];
            if (!t) continue;
            int amount = resource.Get(t);
            sb.Append(t.name).Append(": ").Append(amount);
            Debug.Log($"[ResourceUI] {t.name}: {amount}");
            if (i < Watch.Length - 1) sb.Append("   "); // khoảng trắng
        }

        // ============== In ra dân số ==============
        if (showPeople && people)
        {
            sb.Append("   |  Pop: ")
              .Append(people.Population).Append('/').Append(people.MaxPopulation)
              .Append("  Idle: ").Append(people.Idle);
        }

        text.text = sb.ToString();
    }
}
