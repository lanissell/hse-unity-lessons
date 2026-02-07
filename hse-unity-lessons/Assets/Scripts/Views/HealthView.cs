using System.Collections.Generic;
using UnityEngine;
using Views.Base;

public sealed class HealthView : ViewBase
{
    [SerializeField]
    private GameObject heartPrefab;

    [SerializeField]
    private Transform heartsContainer;

    private readonly List<GameObject> hearts = new List<GameObject>();

    public void Initialize()
    {
        foreach (Transform child in heartsContainer)
        {
            Destroy(child.gameObject);
        }
    }

    public void AddHeart(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            hearts.Add(Instantiate(heartPrefab, heartsContainer));
        }
    }

    public void RemoveHeart(int amount)
    {
        if (hearts.Count == 0)
        {
            return;
        }

        for (int i = 0; i < amount; i++)
        {
            var removed = hearts[^1];
            hearts.Remove(removed);
            Destroy(removed.gameObject);
        }
    }
}
