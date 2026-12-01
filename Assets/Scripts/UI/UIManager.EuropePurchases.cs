using System.Collections.Generic;
using TMPro;
using UnityEngine;

public partial class UIManager
{
    [Header("Week 13: ship purchases, training and passenger orders")]
    [SerializeField] private GameObject purchaseShipPanel, trainUnitPanel, orderPanel;
    [SerializeField] private Transform europePortUnitParent;
    [SerializeField] private List<GameObject> waitingLandUnitsInEuropeIcons = new List<GameObject>();
    [SerializeField] private LandUnit curLandUnit;
    [SerializeField] private UnitDrag curUnitIcon;
    [SerializeField] private TMP_Text orderTitle, purchaseMoneyText, trainMoneyText;
    [SerializeField] private EuropePurchaseOption[] purchaseOptions;
    public bool IsPurchaseOpen => purchaseShipPanel != null && purchaseShipPanel.activeSelf;
    public bool IsTrainOpen => trainUnitPanel != null && trainUnitPanel.activeSelf;
    public bool IsOrderOpen => orderPanel != null && orderPanel.activeSelf;
    public bool IsEuropeSubpanelOpen => IsPurchaseOpen || IsTrainOpen || IsOrderOpen;
    public GameObject PurchaseShipPanel => purchaseShipPanel;
    public GameObject TrainUnitPanel => trainUnitPanel;
    public LandUnit CurLandUnit => curLandUnit;
    public UnitDrag CurUnitIcon => curUnitIcon;
    public void TogglePurchasePanel(bool show)
    {
        if (show && (!IsEuropeOpen || !GameManager.instance.PlayerTurn || DialogManager.instance.IsOpen)) return;
        if (show) { CancelAllProductDrags(); ToggleOrderPanel(false); trainUnitPanel.SetActive(false); }
        purchaseShipPanel.SetActive(show); if (show) RefreshPurchaseOptions();
    }
    public void ToggleTrainPanel(bool show)
    {
        if (show && (!IsEuropeOpen || !GameManager.instance.PlayerTurn || DialogManager.instance.IsOpen)) return;
        if (show) { CancelAllProductDrags(); ToggleOrderPanel(false); purchaseShipPanel.SetActive(false); }
        trainUnitPanel.SetActive(show); if (show) RefreshPurchaseOptions();
    }
    private void CloseEuropeSubpanels()
    {
        ToggleOrderPanel(false);
        if (purchaseShipPanel != null) purchaseShipPanel.SetActive(false);
        if (trainUnitPanel != null) trainUnitPanel.SetActive(false);
    }
    private void RefreshPurchaseOptions()
    {
        if (purchaseOptions == null || GameManager.instance == null || GameManager.instance.PlayerFaction == null) return;
        foreach (var option in purchaseOptions) if (option != null) option.Refresh();
        string text = $"Gold available: {GameManager.instance.PlayerFaction.Money:N0}";
        if (purchaseMoneyText != null) purchaseMoneyText.text = text;
        if (trainMoneyText != null) trainMoneyText.text = text;
    }
    public void AddNewShipInEurope(int id)
    {
        NavalUnit ship = GameManager.instance.PurchaseShip(id);
        if (ship == null) { RefreshPurchaseOptions(); return; }
        TogglePurchasePanel(false); selectedShip = ship; RefreshEurope();
    }
    public void CreateUnitDragInEuropePort(int id)
    {
        LandUnit unit = GameManager.instance.PurchaseLandUnit(id);
        if (unit == null) { RefreshPurchaseOptions(); return; }
        ToggleTrainPanel(false); SetupUnitDragInEuropePort(); UpdateMoneyText();
    }
    private void ClearWaitingEuropeIcons()
    {
        foreach (var obj in waitingLandUnitsInEuropeIcons) if (obj != null) { obj.SetActive(false); Destroy(obj); }
        waitingLandUnitsInEuropeIcons.Clear();
    }
    public void SetupUnitDragInEuropePort()
    {
        ClearWaitingEuropeIcons();
        foreach (LandUnit unit in EuropeManager.instance.LandUnitsInEurope)
        {
            if (unit == null) continue;
            var obj = Instantiate(unitDragPrefab, europePortUnitParent);
            waitingLandUnitsInEuropeIcons.Add(obj); obj.GetComponent<UnitDrag>().UnitInit(unit);
        }
    }
    public void CheckShipArriveWithPassenger(Hex hex)
    {
        foreach (Unit unit in new List<Unit>(hex.UnitsInHex))
            if (unit is NavalUnit ship && ship.Faction == GameManager.instance.PlayerFaction)
                GameManager.instance.CheckPassengerArriving(ship, hex, ship.Faction);
    }
    private bool CanOrder(LandUnit unit)
    {
        if (unit == null || !GameManager.instance.PlayerTurn || DialogManager.instance.IsOpen || unit.Faction != GameManager.instance.PlayerFaction || unit.IsMoving) return false;
        if (unit.UnitStatus != UnitStatus.None && unit.UnitStatus != UnitStatus.ToBoard && unit.UnitStatus != UnitStatus.Hidden) return false;
        return IsEuropeOpen ? EuropeManager.instance.LandUnitsInEurope.Contains(unit) : IsTownOpen &&
            GameManager.instance.CurTown != null && unit.CurHex == GameManager.instance.CurTown.CurHex;
    }
    public void OpenUnitOrders(UnitDrag icon)
    {
        if (icon == null || !CanOrder(icon.LandUnit) || IsPurchaseOpen || IsTrainOpen) return;
        CancelAllProductDrags(); CancelUnitDrags(); curLandUnit = icon.LandUnit; curUnitIcon = icon;
        orderTitle.text = $"{curLandUnit.UnitName}\nChoose an order";
        orderPanel.SetActive(true);
    }
    public void ToggleOrderPanel(bool show)
    {
        if (orderPanel == null) return;
        if (show && !CanOrder(curLandUnit)) return;
        orderPanel.SetActive(show);
        if (!show) { curLandUnit = null; curUnitIcon = null; }
    }
    public void SetOrderForLandUnit(int order)
    {
        if (!IsOrderOpen || !CanOrder(curLandUnit) || order < 0 || order > 2) return;
        LandUnit unit = curLandUnit;
        if (order == 0) unit.UnitStatus = IsEuropeOpen ? UnitStatus.Hidden : UnitStatus.None;
        else if (order == 1) unit.UnitStatus = UnitStatus.ToBoard;
        else if (IsEuropeOpen)
        {
            var list = EuropeManager.instance.LandUnitsInEurope; list.Remove(unit); list.Insert(0, unit);
        }
        else { var list = unit.CurHex.UnitsInHex; list.Remove(unit); list.Insert(0, unit); }
        unit.ChangeStatusIcon(); ToggleOrderPanel(false);
        if (IsEuropeOpen) SetupUnitDragInEuropePort();
        else { DestroyOldUnitDrag(); SetupUnitDragOutsideTown(GameManager.instance.CurTown.CurHex); SetupUnitDragWorkingInTerrain(); }
    }
    public void CancelUnitDrags()
    {
        foreach (var drag in GetComponentsInChildren<UnitDrag>(true)) drag.CancelDrag();
    }
}
