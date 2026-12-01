using UnityEngine;
using UnityEngine.EventSystems;

public class OutsideSlot : MonoBehaviour, IDropHandler
{
    [SerializeField] private Transform unitParent;
    [SerializeField]
    private Town town;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject unitObj = eventData.pointerDrag;
        if (unitObj == null) return;
        UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
        if (unitDrag == null || !unitDrag.IsDragging) return;
        unitDrag.ReturnOutside(unitParent != null ? unitParent : transform);
    }
}
