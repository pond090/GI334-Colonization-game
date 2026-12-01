using System.Collections.Generic;
using TMPro;
using UnityEngine;

public partial class UIManager
{
    [Header("Week 10-11: Europe")]
    [SerializeField] private GameObject europePanel;
    [SerializeField] private Transform toEuropeShipsParent, fromEuropeShipsParent, europePortShipsParent;
    [SerializeField] private CargoSlot[] cargoSlotsEurope = new CargoSlot[6];
    [SerializeField] private StockSlot[] stockSlotsEurope = new StockSlot[16];
    [SerializeField] private TMP_Text moneyText, moneyEuropeText, europeTurnText, europeShipText;
    private readonly List<GameObject> europeShipIcons = new List<GameObject>();
    public bool IsEuropeOpen => europePanel != null && europePanel.activeSelf;
    public bool IsWorldInputBlocked => IsTownOpen || IsEuropeOpen || (DialogManager.instance != null && DialogManager.instance.IsOpen);
    public bool HasProductDrag
    {
        get
        {
            foreach (StockDrag d in GetComponentsInChildren<StockDrag>(true)) if (d.IsDragging) return true;
            foreach (CargoDrag d in GetComponentsInChildren<CargoDrag>(true)) if (d.IsDragging) return true;
            return false;
        }
    }
    public void CancelAllProductDrags()
    {
        foreach (StockDrag d in GetComponentsInChildren<StockDrag>(true)) d.CancelDrag();
        foreach (CargoDrag d in GetComponentsInChildren<CargoDrag>(true)) d.CancelDrag();
    }
    public void ToggleEuropePanel(bool show)
    {
        if (show && (!GameManager.instance.PlayerTurn || (DialogManager.instance != null && DialogManager.instance.IsOpen))) return;
        CloseEuropeSubpanels();
        CancelAllProductDrags();
        foreach (ShipDrag d in GetComponentsInChildren<ShipDrag>(true)) d.CancelDrag();
        if (show && IsTownOpen) ToggleTownPanel(false);
        europePanel.SetActive(show);
        if (show) RefreshEurope();
        else { ClearEuropeIcons(); ClearWaitingEuropeIcons(); selectedShip = null; }
    }
    public void OpenEurope() => ToggleEuropePanel(true);
    public void CloseEurope() => ToggleEuropePanel(false);
    private void ClearEuropeIcons()
    {
        foreach (var obj in europeShipIcons) if (obj != null) { obj.SetActive(false); Destroy(obj); }
        europeShipIcons.Clear();
    }
    public void RefreshEurope()
    {
        if (!IsEuropeOpen) return;
        CancelAllProductDrags();
        ClearEuropeIcons();
        var eu = EuropeManager.instance;
        foreach (var voyage in eu.ShipsToEurope) AddEuropeShip(voyage.Ship, toEuropeShipsParent, voyage.TurnLeft);
        foreach (var voyage in eu.ShipsFromEurope) AddEuropeShip(voyage.Ship, fromEuropeShipsParent, voyage.TurnLeft);
        foreach (var ship in eu.ShipsInEurope) AddEuropeShip(ship, europePortShipsParent, 0);
        if (!eu.IsDocked(selectedShip)) selectedShip = eu.ShipsInEurope.Count == 0 ? null : eu.ShipsInEurope[0];
        for (int i = 0; i < stockSlotsEurope.Length; i++) stockSlotsEurope[i].StockInitEurope(i);
        SetupEuropeCargo(selectedShip);
        SetupUnitDragInEuropePort();
        europeTurnText.text = $"YEAR {GameManager.instance.Year}  |  TURN {GameManager.instance.GameTurn}";
        UpdateMoneyText();
    }
    private void AddEuropeShip(NavalUnit ship, Transform parent, int turns)
    {
        if (ship == null) return;
        var obj = Instantiate(shipInPortPrefab, parent);
        europeShipIcons.Add(obj);
        var icon = obj.GetComponent<ShipInPort>(); icon.UnitInit(ship);
        icon.UpdateTurnText(turns);
        if (turns == 0) obj.AddComponent<ShipDrag>().Init(ship);
    }
    public void SetupEuropeCargo(NavalUnit ship)
    {
        CancelAllProductDrags();
        selectedShip = EuropeManager.instance.IsDocked(ship) ? ship : null;
        for (int i = 0; i < cargoSlotsEurope.Length; i++)
        {
            bool active = selectedShip != null && i < selectedShip.CargoHoldNum;
            cargoSlotsEurope[i].gameObject.SetActive(active);
            if (active) cargoSlotsEurope[i].SlotInit(selectedShip, i);
        }
        europeShipText.text = selectedShip == null ? "No ship in port" : $"{selectedShip.UnitName}  |  {selectedShip.CargoHoldNum} holds";
        foreach (var obj in europeShipIcons) if (obj != null) obj.GetComponent<ShipInPort>().RefreshSelection();
    }
    private void RefreshEuropeCargo()
    {
        foreach (var slot in cargoSlotsEurope) if (slot != null && slot.gameObject.activeSelf) slot.Refresh();
        foreach (var slot in stockSlotsEurope) if (slot != null && slot.gameObject.activeInHierarchy) slot.UpdateStockText();
    }
    public void UpdateMoneyText()
    {
        var player = GameManager.instance.PlayerFaction;
        if (player == null) return;
        if (moneyText != null) moneyText.text = $"GOLD  {player.Money:N0}";
        if (moneyEuropeText != null) moneyEuropeText.text = $"GOLD  {player.Money:N0}";
        RefreshPurchaseOptions();
    }
    public void UpdateMoneyEuropeText() => UpdateMoneyText();
    public bool CanAccessCargo(NavalUnit ship, bool europe, Town town)
    {
        if (ship == null || ship.IsMoving || ship.Faction != GameManager.instance.PlayerFaction || !GameManager.instance.PlayerTurn) return false;
        return europe ? IsEuropeOpen && !IsEuropeSubpanelOpen && EuropeManager.instance.IsDocked(ship) : IsTownOpen && town != null &&
            GameManager.instance.CurTown == town && ship.CurHex == town.CurHex && ship.Faction == town.Faction;
    }
}
