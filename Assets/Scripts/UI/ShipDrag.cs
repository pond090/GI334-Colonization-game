using UnityEngine;
using UnityEngine.EventSystems;

public class ShipDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public NavalUnit Ship { get; private set; }
    private Transform home;
    private Vector2 position;
    private UnityEngine.UI.Image image;
    private Canvas canvas;
    private bool dragging, restorePending;
    public void Init(NavalUnit ship) { Ship = ship; image = GetComponent<UnityEngine.UI.Image>(); }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!EuropeManager.instance.IsDocked(Ship) || !UIManager.instance.IsEuropeOpen || !GameManager.instance.PlayerTurn) return;
        home = transform.parent; position = ((RectTransform)transform).anchoredPosition;
        dragging = true; transform.SetParent(UIManager.instance.transform, true); transform.SetAsLastSibling();
        canvas = GetComponent<Canvas>(); if (canvas == null) canvas = gameObject.AddComponent<Canvas>();
        canvas.overrideSorting = true; canvas.sortingOrder = 252;
        image.raycastTarget = false;
    }
    public void OnDrag(PointerEventData eventData) { if (dragging) transform.position = eventData.position; }
    public void OnEndDrag(PointerEventData eventData) => CancelDrag();
    public void CancelDrag() { if (!dragging) return; dragging = false; Restore(); }
    private void OnDisable() { if (dragging) { dragging = false; restorePending = true; } }
    private void LateUpdate() { if (restorePending) Restore(); }
    private void Restore()
    {
        if (home != null) { transform.SetParent(home, false); ((RectTransform)transform).anchoredPosition = position; }
        if (canvas != null) canvas.overrideSorting = false;
        if (image != null) image.raycastTarget = true; restorePending = false;
    }
}
