using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class ItemDragSource : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Which item this palette icon represents")]
    public int itemId;

    private CanvasGroup canvasGroup;
    private Transform originalParent;
    private Vector2 originalAnchoredPosition;
    private Transform dragLayer;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Start()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        dragLayer = (canvas != null) ? canvas.transform : transform.root;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        originalAnchoredPosition = GetComponent<RectTransform>().anchoredPosition;

        transform.SetParent(dragLayer, true);

        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        // Always return the palette icon to its original spot
        transform.SetParent(originalParent, false);

        RectTransform rt = GetComponent<RectTransform>();
        rt.anchoredPosition = originalAnchoredPosition;
        rt.localRotation = Quaternion.identity;
        rt.localScale = Vector3.one;
    }
}