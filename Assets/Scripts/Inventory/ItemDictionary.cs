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

            // IMPORTANT: Don't reassign the ID - use the ID that's already set on the prefab!
            // item.Id = i;  // <-- REMOVE THIS LINE
            
            // Only assign ID if it's 0 (uninitialized)
            if (item.Id == 0)
            {
                item.Id = i;
            }

            dict[item.Id] = prefabs[i];
            Debug.Log($"[ItemDictionary] Registered item '{prefabs[i].name}' with ID {item.Id}");
        }

        Debug.Log($"[ItemDictionary] Built with {dict.Count} items.");
    }

    public GameObject GetItemPrefab(int itemId)
    {
        if (dict.TryGetValue(itemId, out GameObject prefab))
        {
            return prefab;
        }

        Debug.LogWarning($"[ItemDictionary] ID {itemId} not found.");
        return null;
    }
}