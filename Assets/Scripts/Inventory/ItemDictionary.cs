using System.Collections.Generic;
using UnityEngine;

public class ItemDictionary : MonoBehaviour
{
    private Dictionary<int, GameObject> dict = new Dictionary<int, GameObject>();

    public void BuildDictionary(GameObject[] prefabs)
    {
        dict.Clear();

        if (prefabs == null || prefabs.Length == 0)
        {
            Debug.LogWarning("ItemDictionary: No prefabs provided.");
            return;
        }

        for (int i = 0; i < prefabs.Length; i++)
        {
            if (prefabs[i] == null) continue;

            Item item = prefabs[i].GetComponent<Item>();
            if (item == null)
            {
                Debug.LogWarning($"Prefab '{prefabs[i].name}' at index {i} " +
                                 $"has no Item component. Skipping.");
                continue;
            }

            item.Id = i;
            dict[i] = prefabs[i];
        }

        Debug.Log($"[ItemDictionary] Built with {dict.Count} items.");
    }

    public GameObject GetItemPrefab(int itemId)
    {
        dict.TryGetValue(itemId, out GameObject prefab);

        if (prefab == null)
            Debug.LogWarning($"[ItemDictionary] ID {itemId} not found.");

        return prefab;
    }
}