using UnityEngine;
using UnityEngine.EventSystems;

public class StockDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private StockSlot stockSlot;
    [SerializeField] private UnityEngine.UI.Image image;
    [SerializeField] private Cargo cargo;
    [SerializeField] private Transform iconParent;
    private Town sourceTown;
    private bool europe;
    private bool dragging;
    private bool restorePending;
    private Canvas dragCanvas;
    public UnityEngine.UI.Image Image => image;
    public Cargo Cargo => cargo;
    public bool IsDragging => dragging;

    public void StockDragInit(StockSlot slot)
    {
        stockSlot = slot;
        image.sprite = slot.Image.sprite;
        iconParent = slot.transform;
        dragCanvas = GetComponent<Canvas>();
        RestoreVisual();
    }

    public void SetAvailable(bool available)
    {
        if (!dragging) image.raycastTarget = available;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (dragging || stockSlot == null || stockSlot.Quantity <= 0 ||
            !(stockSlot.IsEurope ? UIManager.instance.IsEuropeOpen : UIManager.instance.IsTownOpen) || !GameManager.instance.PlayerTurn) return;
        if (restorePending) RestoreVisual();
        europe = stockSlot.IsEurope;
        sourceTown = stockSlot.Town;
        int amount = Mathf.Min(100, stockSlot.Quantity);
        cargo = new Cargo(stockSlot.ProductId, amount);
        dragging = true;
        if (!europe) stockSlot.UpdateQuantityStock(-amount);
        transform.SetParent(UIManager.instance.transform, true);
        transform.SetAsLastSibling();
        if (dragCanvas != null) { dragCanvas.overrideSorting = true; dragCanvas.sortingOrder = 250; }
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragging) transform.position = eventData.position;
    }

    public bool TryLoadInto(NavalUnit ship, int holdId)
    {
        if (!dragging || cargo == null || cargo.Quantity <= 0 || !UIManager.instance.CanAccessCargo(ship, europe, sourceTown)) return false;
        int before = cargo.Quantity;
        if (europe) cargo.Quantity -= EuropeManager.instance.Buy(ship, holdId, cargo.ProductID, cargo.Quantity);
        else cargo.Quantity = ship.AddCargo(holdId, cargo);
        UIManager.instance.RefreshCargoSlots();
        return cargo.Quantity < before;
    }

    public void OnEndDrag(PointerEventData eventData) => CancelDrag();
    private void OnDisable() => FinishReservation(false);
    private void OnDestroy() => FinishReservation(false);
    private void LateUpdate()
    {
        if (restorePending) RestoreVisual();
    }

    // Only the unaccepted portion is refunded, including Escape, closing the town, and ending a turn.
    public void CancelDrag() => FinishReservation(true);

    private void FinishReservation(bool restoreVisual)
    {
        if (!dragging) return;
        dragging = false;
        if (!europe && sourceTown != null && cargo != null)
            sourceTown.Warehouse[cargo.ProductID] += cargo.Quantity;
        if (cargo != null) cargo.Quantity = 0;
        restorePending = true;
        if (restoreVisual) RestoreVisual();
        if (stockSlot != null) stockSlot.UpdateStockText();
        sourceTown = null;
    }

    private void RestoreVisual()
    {
        // Unity forbids reparenting during an ancestor's OnDisable. The refund happens
        // immediately, while visual restoration waits until initialization or LateUpdate.
        if (iconParent != null)
        {
            transform.SetParent(iconParent, false);
            ((RectTransform)transform).anchoredPosition = ((RectTransform)stockSlot.Image.transform).anchoredPosition;
        }
        if (dragCanvas != null) dragCanvas.overrideSorting = false;
        restorePending = false;
    }
}
