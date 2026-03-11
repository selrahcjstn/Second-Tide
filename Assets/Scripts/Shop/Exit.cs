using UnityEngine;

public class Exit : MonoBehaviour
{
    public GameObject shop;

    public void ExitShop()
    {
        shop?.SetActive(false);
    }
}
