using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Slot OriginalSlot { get; private set; }

    private CanvasGroup canvasGroup;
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
        OriginalSlot = GetComponentInParent<Slot>();
        if (OriginalSlot == null) return;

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

        Item item = GetComponent<Item>();

        if (!EventSystem.current.IsPointerOverGameObject())
        {
            if (item != null && item.isUndroppable)
            {
                if (OriginalSlot != null)
                {
                    SnapToSlot(OriginalSlot);
                    OriginalSlot.currentItem = gameObject;
                }
                return;
            }

            if (OriginalSlot != null) OriginalSlot.currentItem = null;
            Destroy(gameObject);
            return;
        }

        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D[] hits = Physics2D.OverlapPointAll(mouseWorldPos);

        foreach (Collider2D hit in hits)
        {
            Pond pond = hit.GetComponent<Pond>();
            if (pond != null)
            {
                if (pond.TryPlantFish(item, OriginalSlot))
                {
                    return;
                }
            }
        }

        if (transform.parent == dragLayer)
        {
            if (OriginalSlot != null)
            {
                SnapToSlot(OriginalSlot);
                OriginalSlot.currentItem = gameObject;
            }
        }
    }

    public void SnapToSlot(Slot slot)
    {
        if (slot == null) return;
        transform.SetParent(slot.transform, false);
        RectTransform rt = GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.localRotation = Quaternion.identity;
            rt.localScale = Vector3.one;
        }
    }
}