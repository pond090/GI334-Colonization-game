using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class UnitDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    [SerializeField] private UnityEngine.UI.Image statusIcon;
    private bool dragging, restorePending;
    public bool IsDragging => dragging;
    public void CheckStatusIcon()
    {
        if (statusIcon == null || landUnit == null) return;
        var sprites = landUnit.StatusSpritesList;
        bool show = landUnit.UnitStatus == UnitStatus.ToBoard && sprites != null && sprites.Length > 2 && sprites[2] != null;
        statusIcon.gameObject.SetActive(show); if (show) statusIcon.sprite = sprites[2];
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right) UIManager.instance.OpenUnitOrders(this);
    }
    public void CancelDrag()
    {
        if (!dragging) return; dragging = false; RestoreVisual();
    }
    private void OnDisable() { if (dragging) { dragging = false; restorePending = true; } }
    private void LateUpdate() { if (restorePending) RestoreVisual(); }
    private void RestoreVisual()
    {
        if (iconParent != null) { transform.SetParent(iconParent, false); transform.localPosition = Vector3.zero; }
        unitImage.raycastTarget = true; restorePending = false;
    }

    [SerializeField]
    private UnityEngine.UI.Image unitImage;

    [SerializeField]
    private LandUnit landUnit;
    public LandUnit LandUnit { get { return landUnit; } set { landUnit = value; } }

    [SerializeField]
    private Transform iconParent;
    public Transform IconParent { get { return iconParent; } set { iconParent = value; } }

    [SerializeField]
    private TerrainSlot terrainSlot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UnitInit(LandUnit landUnit)
    {
        unitImage.sprite = landUnit.UnitSprite.sprite;
        this.landUnit = landUnit;
        iconParent = transform.parent; CheckStatusIcon();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || !UIManager.instance.IsTownOpen || UIManager.instance.IsOrderOpen ||
            landUnit == null || landUnit.UnitStatus == UnitStatus.ToBoard || !GameManager.instance.PlayerTurn) return;
        dragging = true;
        iconParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        unitImage.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragging) transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        CancelDrag();
    }

    public void QuitOldTerrainSlot()
    {
        if (terrainSlot != null)
        {
            terrainSlot.Hex.Labor = null;
            terrainSlot.Hex.YieldID = -1;
            terrainSlot = null;
            UIManager.instance.RefreshProduction();
        }
    }

    public void ReturnOutside(Transform outsideParent)
    {
        QuitOldTerrainSlot();
        iconParent = outsideParent;
        transform.SetParent(outsideParent, false);
        transform.localPosition = Vector3.zero;
        landUnit.UnitStatus = UnitStatus.None;
        landUnit.gameObject.SetActive(true);
    }

    public void WorkAtNewTerrainSlot(TerrainSlot terrainSlot)
    {
        this.terrainSlot = terrainSlot;
    }
}
