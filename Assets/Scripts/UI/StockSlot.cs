using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class StockSlot : MonoBehaviour, IDropHandler
{
    [SerializeField] private Town town;
    [SerializeField] private int productId;
    [SerializeField] private int quantity;
    [SerializeField] private TMP_Text stockText;
    [SerializeField] private UnityEngine.UI.Image image;
    [SerializeField] private StockDrag stockDrag;
    private bool europe;
    public bool IsEurope => europe;
    public Town Town => town;
    public int ProductId => productId;
    public int Quantity => europe ? (EuropeManager.instance.EuropeStocks[productId]?.Quantity ?? 0) : town == null ? 0 : town.Warehouse[productId];
    public TMP_Text StockText => stockText;
    public UnityEngine.UI.Image Image => image;
    public void StockInit(int i, Town t) { Init(i, t, false); }
    public void StockInitEurope(int i) { Init(i, null, true); }
    private void Init(int id, Town t, bool eu)
    {
        if (stockDrag != null) stockDrag.CancelDrag();
        town = t; productId = id; europe = eu;
        image.sprite = UIManager.instance.ProductIcon(id);
        if (stockDrag == null) stockDrag = Instantiate(UIManager.instance.StockDragPrefab, transform).GetComponent<StockDrag>();
        stockDrag.StockDragInit(this); UpdateStockText();
    }
    public void UpdateStockText()
    {
        quantity = Quantity;
        EUStock market = europe ? EuropeManager.instance.EuropeStocks[productId] : null;
        stockText.text = market != null ? $"{market.BidPrice}/{market.AskPrice}" : quantity.ToString();
        if (stockDrag != null) stockDrag.SetAvailable(quantity > 0);
    }
    public void UpdateQuantityStock(int amount)
    {
        if (town == null || europe) return;
        town.Warehouse[productId] = Mathf.Max(0, town.Warehouse[productId] + amount);
        UpdateStockText();
    }
    public void CancelDrag() { if (stockDrag != null) stockDrag.CancelDrag(); }
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;
        var cargo = eventData.pointerDrag.GetComponent<CargoDrag>();
        if (cargo != null) cargo.TryUnloadInto(this);
    }
}
