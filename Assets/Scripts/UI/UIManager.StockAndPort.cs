using System.Collections.Generic;
using TMPro;
using UnityEngine;

public partial class UIManager
{
    [Header("Week 9: warehouse and harbor")]
    [SerializeField] private StockSlot[] stockSlots = new StockSlot[16];
    [SerializeField] private GameObject stockDragPrefab;
    public GameObject StockDragPrefab => stockDragPrefab;
    [SerializeField] private List<GameObject> allShipIcons = new List<GameObject>();
    public List<GameObject> AllShipIcons => allShipIcons;
    [SerializeField] private GameObject shipInPortPrefab;
    [SerializeField] private Transform portShipsParent;
    [SerializeField] private CargoSlot[] cargoSlots = new CargoSlot[6];
    [SerializeField] private TMP_Text portShipText;
    [SerializeField] private NavalUnit selectedShip;
    public NavalUnit SelectedShip => selectedShip;

    public bool IsStockDragging
    {
        get
        {
            foreach (StockDrag drag in GetComponentsInChildren<StockDrag>(true))
                if (drag.IsDragging) return true;
            return false;
        }
    }

    public void CheckActiveUIPanel()
    {
        if (IsTownOpen) ToggleTownPanel(false);
        if (IsEuropeOpen) ToggleEuropePanel(false);
    }

    public void SetupStockSlots(Hex hex)
    {
        for (int i = 0; i < stockSlots.Length; i++)
            if (stockSlots[i] != null) stockSlots[i].StockInit(i, hex.Town);
    }

    public void RefreshStockSlots()
    {
        foreach (StockSlot slot in stockSlots)
            if (slot != null) slot.UpdateStockText();
    }

    public void CancelStockDrags()
    {
        foreach (StockSlot slot in stockSlots)
            if (slot != null) slot.CancelDrag();
    }

    private void SetupShipsInPort(Hex hex)
    {
        DestroyAllShipIcons();
        DisableAllCargoSlots();
        if (shipInPortPrefab == null || portShipsParent == null) return;
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (!(unit is NavalUnit ship) || ship.Faction != hex.Town.Faction || ship.IsMoving) continue;
            GameObject obj = Instantiate(shipInPortPrefab, portShipsParent);
            allShipIcons.Add(obj);
            obj.GetComponent<ShipInPort>().UnitInit(ship);
            if (selectedShip == null) selectedShip = ship;
        }
        SetupCargoSlot(selectedShip);
    }

    public void SetupCargoSlot(NavalUnit ship)
    {
        if (IsEuropeOpen) { SetupEuropeCargo(ship); return; }
        CancelAllProductDrags();
        Town town = GameManager.instance.CurTown;
        if (ship == null || town == null || ship.CurHex != town.CurHex || ship.Faction != town.Faction)
        {
            DisableAllCargoSlots();
            return;
        }
        selectedShip = ship;
        for (int i = 0; i < cargoSlots.Length; i++)
        {
            if (cargoSlots[i] == null) continue;
            bool available = i < ship.CargoHoldNum;
            cargoSlots[i].gameObject.SetActive(available);
            if (available) cargoSlots[i].SlotInit(ship, i);
        }
        if (portShipText != null) portShipText.text = $"{ship.UnitName}  |  {ship.CargoHoldNum} holds";
        foreach (GameObject obj in allShipIcons)
            if (obj != null) obj.GetComponent<ShipInPort>().RefreshSelection();
    }

    public void RefreshCargoSlots()
    {
        foreach (CargoSlot slot in cargoSlots)
            if (slot != null && slot.gameObject.activeSelf) slot.Refresh();
        RefreshStockSlots();
        RefreshEuropeCargo();
        UpdateMoneyText();
    }

    private void DestroyAllShipIcons()
    {
        foreach (GameObject obj in allShipIcons)
            if (obj != null) { obj.SetActive(false); Destroy(obj); }
        allShipIcons.Clear();
        selectedShip = null;
    }

    private void DisableAllCargoSlots()
    {
        foreach (CargoSlot slot in cargoSlots)
            if (slot != null) slot.gameObject.SetActive(false);
        selectedShip = null;
        if (portShipText != null) portShipText.text = "No ship in port";
    }
}
