using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public GameObject inventoryUI;
    public GameObject slotPrefab;
    public int inventorySize;
    public GameObject[] itemPrefabs;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < inventorySize; i++)
        {
            Slot slot = Instantiate(slotPrefab, inventoryUI.transform).GetComponent<Slot>();

            if(i < itemPrefabs.Length)
            {
                GameObject item = Instantiate(itemPrefabs[i], slot.transform);

                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = item;
            }
        }
    }

}
