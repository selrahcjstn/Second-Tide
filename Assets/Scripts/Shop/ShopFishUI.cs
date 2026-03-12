using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopFishUI : MonoBehaviour
{
    public Image fishIcon;
    public TextMeshProUGUI quantityText;

    public void Setup(Item item)
    {
        if (item != null)
        {
            fishIcon.sprite = item.GetComponent<Image>().sprite;
            quantityText.text = item.stackSize.ToString();
        }
    }
}