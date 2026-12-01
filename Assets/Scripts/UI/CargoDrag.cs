using UnityEngine;
using UnityEngine.EventSystems;

// The same component drives each hold's existing product Image, keeping fixed hold indices.
public class CargoDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private CargoSlot slot;
    private NavalUnit ship;
    private int hold;
    private Cargo cargo;
    private Town town;
    private bool europe, dragging, restorePending;
    private Transform home;
    private Vector2 homePosition;
    private UnityEngine.UI.Image image;
    private Canvas canvas;
    public bool IsDragging => dragging;
    public void Init(CargoSlot value)
    {
        slot = value; image = GetComponent<UnityEngine.UI.Image>();
        home = transform.parent; homePosition = ((RectTransform)transform).anchoredPosition;
        canvas = GetComponent<Canvas>();
        if (canvas == null) canvas = gameObject.AddComponent<Canvas>();
        if (GetComponent<UnityEngine.UI.GraphicRaycaster>() == null) gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (dragging || slot == null) return;
        europe = UIManager.instance.IsEuropeOpen;
        town = GameManager.instance.CurTown; ship = slot.Ship; hold = slot.HoldId;
        if (!UIManager.instance.CanAccessCargo(ship, europe, town)) return;
        Cargo stored = ship.GetCargo(hold);
        if (stored == null || stored.Quantity <= 0) return;
        if (restorePending) RestoreVisual();
        cargo = new Cargo(stored.ProductID, stored.Quantity); stored.Quantity = 0;
        dragging = true;
        transform.SetParent(UIManager.instance.transform, true); transform.SetAsLastSibling();
        canvas.overrideSorting = true; canvas.sortingOrder = 251;
        image.raycastTarget = false;
    }
    public void OnDrag(PointerEventData eventData) { if (dragging) transform.position = eventData.position; }
    public bool TryUnloadInto(StockSlot target)
    {
        if (!dragging || cargo == null || cargo.Quantity <= 0 || target.ProductId != cargo.ProductID ||
            target.IsEurope != europe || !UIManager.instance.CanAccessCargo(ship, europe, town)) return false;
        if (europe) cargo.Quantity -= EuropeManager.instance.Sell(ship, cargo.ProductID, cargo.Quantity);
        else
        {
            if (target.Town != town) return false;
            target.UpdateQuantityStock(cargo.Quantity); cargo.Quantity = 0;
        }
        target.UpdateStockText(); UIManager.instance.UpdateMoneyText(); return cargo.Quantity == 0;
    }
    public void OnEndDrag(PointerEventData eventData) => CancelDrag();
    public void CancelDrag() => Finish(true);
    private void OnDisable() => Finish(false);
    private void OnDestroy() => Finish(false);
    private void LateUpdate() { if (restorePending) { RestoreVisual(); if (slot != null) slot.Refresh(); } }
    private void Finish(bool visual)
    {
        if (!dragging) return;
        dragging = false;
        if (ship != null && cargo != null && cargo.Quantity > 0)
            cargo.Quantity = ship.AddCargo(hold, cargo);
        restorePending = true;
        if (visual) { RestoreVisual(); if (slot != null) slot.Refresh(); UIManager.instance.RefreshCargoSlots(); }
    }
    private void RestoreVisual()
    {
        if (home != null) { transform.SetParent(home, false); ((RectTransform)transform).anchoredPosition = homePosition; }
        if (canvas != null) canvas.overrideSorting = false;
        image.raycastTarget = true; restorePending = false;
    }
}
