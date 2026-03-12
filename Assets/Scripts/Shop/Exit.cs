using UnityEngine;

public class Exit : MonoBehaviour
{
    public GameObject shop;

    public void ExitShop()
    {
        if (shop == null) return;

        ShopManager manager = shop.GetComponent<ShopManager>();

        if (manager != null && manager.sellGridPanel != null && manager.sellGridPanel.activeSelf)
        {
            manager.SwitchToBuyMode();
        }
        else
        {
            shop.SetActive(false);
        }
    }
}