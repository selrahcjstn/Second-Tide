using UnityEngine;

public class ShopInteract : MonoBehaviour
{
    [Header("UI Connection")]
    public GameObject shopUI;

    private bool isPlayerInRange = false;

    void Start()
    {
        if (shopUI != null)
        {
            shopUI.SetActive(false);
        }
    }

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            bool isOpen = shopUI.activeSelf;
            shopUI.SetActive(!isOpen);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        isPlayerInRange = false;

        if (shopUI != null && shopUI.activeSelf)
            shopUI.SetActive(false);
    }

    public void ShowItem(ShopItemData item)
    {
        if (item == null)
        {
            Debug.LogWarning("ShowItem called with null item.");
            return;
        }
    }
}