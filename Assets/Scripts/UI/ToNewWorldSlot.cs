using UnityEngine;
using UnityEngine.EventSystems;
public class ToNewWorldSlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;
        var drag = eventData.pointerDrag.GetComponent<ShipDrag>();
        if (drag != null) EuropeManager.instance.AllowToGoToNewWorld(drag.Ship);
    }
}
