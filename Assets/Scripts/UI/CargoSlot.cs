using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class CargoSlot : MonoBehaviour, IDropHandler
{
    [SerializeField] private NavalUnit ship;
    [SerializeField] private int holdId;
    [SerializeField] private UnityEngine.UI.Image productImage;
    [SerializeField] private TMP_Text quantityText;
    public NavalUnit Ship => ship;
    public int HoldId => holdId;

    public void SlotInit(NavalUnit navalUnit, int id)
    {
        ship = navalUnit;
        holdId = id;
        var drag = productImage.GetComponent<CargoDrag>();
        if (drag == null) { drag = productImage.gameObject.AddComponent<CargoDrag>(); drag.Init(this); }
        Refresh();
    }

    public void Refresh()
    {
        var drag = productImage.GetComponent<CargoDrag>();
        if (drag != null && drag.IsDragging) return;
        LandUnit passenger = ship == null ? null : ship.GetPassengerInHold(holdId);
        if (passenger != null)
        {
            productImage.enabled = true; productImage.sprite = passenger.UnitSprite.sprite; productImage.raycastTarget = false;
            quantityText.text = "Passenger"; return;
        }
        Cargo cargo = ship == null ? null : ship.GetCargo(holdId);
        bool hasCargo = cargo != null && cargo.Quantity > 0;
        productImage.enabled = hasCargo;
        productImage.raycastTarget = hasCargo;
        if (hasCargo) productImage.sprite = UIManager.instance.ProductIcon(cargo.ProductID);
        quantityText.text = hasCargo ? $"{cargo.Quantity}/100" : "0/100";
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null || ship == null) return;
        StockDrag drag = eventData.pointerDrag.GetComponent<StockDrag>();
        if (drag != null) drag.TryLoadInto(ship, holdId);
    }
}
