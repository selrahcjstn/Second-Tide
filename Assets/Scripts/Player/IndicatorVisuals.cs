// Create a simple indicator prefab script to put on the indicator GameObject
using UnityEngine;

public class IndicatorVisual : MonoBehaviour
{
    void Start()
    {
        var spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(0, 1, 0, 0.5f); // Semi-transparent green
        }
        
        transform.localScale = Vector3.one * 0.5f;
    }
}