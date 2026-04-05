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
        bool droppedOutsideUI = !EventSystem.current.IsPointerOverGameObject();

        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        Item item = GetComponent<Item>();

        if (droppedOutsideUI)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                if (OriginalSlot != null)
                {
                    SnapToSlot(OriginalSlot);
                    OriginalSlot.currentItem = gameObject;
                }
                return;
            }

            Vector2 dropWorldPos = cam.ScreenToWorldPoint(eventData.position);

            Collider2D[] hits = Physics2D.OverlapPointAll(dropWorldPos);
            if (hits == null || hits.Length == 0)
                hits = Physics2D.OverlapCircleAll(dropWorldPos, 0.25f);

            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit == null) continue;

                Pond pond = hit.GetComponent<Pond>();
                if (pond == null) pond = hit.GetComponentInParent<Pond>();

                if (pond == null)
                {
                    PondWaterEdge edge = hit.GetComponent<PondWaterEdge>();
                    if (edge == null) edge = hit.GetComponentInParent<PondWaterEdge>();
                    if (edge != null) pond = edge.pond;
                }

                if (pond == null) continue;

                if (OriginalSlot != null)
                {
                    SnapToSlot(OriginalSlot);
                    OriginalSlot.currentItem = gameObject;
                }

                if (item != null && item.GetComponent<FeedItem>() != null)
                {
                    pond.TryFeed(item, OriginalSlot);
                    return;
                }

                pond.TryPlantFish(item, OriginalSlot);
                return;
            }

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