using UnityEngine;

[System.Serializable]
public class InventoryFishItem
{
    public FishData fish;
    public FishData.FishType quality;
    public float value;
    public Sprite sprite;

    public InventoryFishItem(FishData fish, FishData.FishType quality, float value, Sprite sprite = null)
    {
        this.fish = fish;
        this.quality = quality;
        this.value = value;
        this.sprite = sprite;
    }
}