using System.Collections.Generic;
using UnityEngine;

public partial class GameManager
{
    public bool CheckShipPriceAndMoney(int id) => id >= 0 && id < 5 && id < navalUnitData.Length &&
        navalUnitData[id] != null && navalUnitData[id].price > 0 && playerFaction != null && playerFaction.Money >= navalUnitData[id].price;
    public bool CheckLandUnitPriceAndMoney(int id) => id >= 0 && id < landUnitData.Length && id != 3 && id != 4 &&
        landUnitData[id] != null && landUnitData[id].price > 0 && playerFaction != null && playerFaction.Money >= landUnitData[id].price;
    public NavalUnit GenerateHiddenShip(int id)
    {
        GameObject obj = Instantiate(navalUnitPrefab, playerFaction.UnitParent);
        obj.SetActive(false);
        NavalUnit ship = obj.GetComponent<NavalUnit>();
        ship.UnitInit(this, playerFaction, navalUnitData[id]);
        ship.UnitStatus = UnitStatus.Hidden; ship.CurHex = null;
        playerFaction.Units.Add(ship); return ship;
    }
    public LandUnit GenerateHiddenLandUnit(int id)
    {
        GameObject obj = Instantiate(landUnitPrefab, playerFaction.UnitParent);
        obj.SetActive(false);
        LandUnit unit = obj.GetComponent<LandUnit>();
        unit.UnitInit(this, playerFaction, landUnitData[id]);
        unit.UnitStatus = UnitStatus.Hidden; unit.CurHex = null;
        playerFaction.Units.Add(unit); return unit;
    }
    public NavalUnit PurchaseShip(int id)
    {
        if (!playerTurn || !UIManager.instance.IsEuropeOpen || !UIManager.instance.IsPurchaseOpen ||
            DialogManager.instance.IsOpen || !CheckShipPriceAndMoney(id)) return null;
        NavalUnit ship = GenerateHiddenShip(id);
        EuropeManager.instance.ShipsInEurope.Add(ship);
        playerFaction.Money -= navalUnitData[id].price;
        return ship;
    }
    public LandUnit PurchaseLandUnit(int id)
    {
        if (!playerTurn || !UIManager.instance.IsEuropeOpen || !UIManager.instance.IsTrainOpen ||
            DialogManager.instance.IsOpen || !CheckLandUnitPriceAndMoney(id)) return null;
        LandUnit unit = GenerateHiddenLandUnit(id);
        EuropeManager.instance.LandUnitsInEurope.Add(unit);
        playerFaction.Money -= landUnitData[id].price;
        return unit;
    }
    public void CheckIfPassengerReadyToBoardShip(NavalUnit ship, Hex hex, Faction faction)
    {
        if (ship == null || hex == null || !hex.HasTown || hex.Town.Faction != faction || ship.CurHex != hex) return;
        foreach (Unit unit in new List<Unit>(hex.UnitsInHex))
        {
            if (!ship.HasFreeHold) break;
            if (unit is LandUnit land && land.Faction == faction && land.UnitStatus == UnitStatus.ToBoard)
                ship.TryBoardPassenger(land);
        }
    }
    public void CheckPassengerArriving(NavalUnit ship, Hex hex, Faction faction)
    {
        if (ship == null || hex == null || ship.CurHex != hex || ship.Faction != faction || !hex.HasTown || hex.Town.Faction != faction) return;
        foreach (LandUnit unit in new List<LandUnit>(ship.Passengers)) ship.DisembarkPassenger(unit, hex);
    }
}
