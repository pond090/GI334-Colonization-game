using System.Collections.Generic;
using UnityEngine;

public enum NavalUnitType
{
    Caravel,
    Merchantman,
    Galleon,
    Privateer,
    Frigate,
    ManOWar
}

public partial class NavalUnit : Unit
{
    [SerializeField]
    private NavalUnitType navalUnitType;
    public NavalUnitType NavalUnitType { get { return navalUnitType; } set { navalUnitType = value; } }

    [SerializeField]
    private bool armed = false;

    [SerializeField]
    private int cargoHoldNum;
    public int CargoHoldNum { get { return cargoHoldNum; } }

    [SerializeField] private List<Cargo> cargoList = new List<Cargo>();
    public List<Cargo> CargoList => cargoList;

    private void EnsureCargoHolds()
    {
        while (cargoList.Count < cargoHoldNum) cargoList.Add(null);
    }

    public Cargo GetCargo(int holdId)
    {
        if (holdId < 0 || holdId >= cargoHoldNum) return null;
        EnsureCargoHolds();
        return cargoList[holdId];
    }

    // Holds are indexed, including empty ones. Each holds at most 100 of one product.
    // The returned quantity remains with the source; the input Cargo is never consumed implicitly.
    public int AddCargo(int holdId, Cargo newCargo)
    {
        if (newCargo == null) return 0;
        if (holdId < 0 || holdId >= cargoHoldNum || newCargo.ProductID < 0 ||
            newCargo.ProductID >= FieldProduction.ProductCount || newCargo.Quantity <= 0)
            return Mathf.Max(0, newCargo.Quantity);
        EnsureCargoHolds();
        if (GetPassengerInHold(holdId) != null) return newCargo.Quantity;
        Cargo current = cargoList[holdId];
        if (current != null && current.Quantity > 0 && current.ProductID != newCargo.ProductID)
            return newCargo.Quantity;
        int stored = current == null ? 0 : current.Quantity;
        int accepted = Mathf.Min(Mathf.Max(0, 100 - stored), newCargo.Quantity);
        if (accepted > 0) cargoList[holdId] = new Cargo(newCargo.ProductID, stored + accepted);
        return newCargo.Quantity - accepted;
    }

    [SerializeField]
    private List<LandUnit> passengers = new List<LandUnit>();
    public List<LandUnit> Passengers { get { return passengers; } set { passengers = value; } }

    [SerializeField]
    private GameObject passengerParent;
    public GameObject PassengerParent { get { return passengerParent; } }

    public void UnitInit(GameManager gameMgr, Faction fact, NavalUnitData data)
    {
        base.gameMgr = gameMgr;
        faction = fact;
        flagSprite.sprite = fact.ShieldIcon;

        unitName = data.unitName;
        movePointMax = data.movePointMax;
        movePoint = data.movePointMax;
        strength = data.strength;
        visualRange = data.visualRange;
        unitSprite.sprite = data.shipIcon;

        navalUnitType = data.navalUnitType;
        armed = data.armed;
        cargoHoldNum = data.cargoHoldNum;
        cargoList.Clear();
        EnsureCargoHolds();
    }

    public override void PrepareMoveToHex(Hex targetHex) //Begin to move by RC or AI auto movement
    {
        if (targetHex == null || curHex == null || isMoving) return;
        if (targetHex.HexType != HexType.Ocean &&
            (!targetHex.HasTown || targetHex.Town.Faction != faction)) return;
        foreach (Unit other in targetHex.UnitsInHex)
            if (other is NavalUnit && other.Faction != faction)
            {
                if (faction == gameMgr.PlayerFaction) AttackUnit(targetHex, other);
                return;
            }
        base.PrepareMoveToHex(targetHex);
        if (isMoving && curHex.HasTown) gameMgr.CheckIfPassengerReadyToBoardShip(this, curHex, faction);
    }

    protected override void StayOnHex(Hex hex)
    {
        base.StayOnHex(hex);

        foreach (LandUnit passenger in passengers)
        {
            //Remove passenger from old ocean hex
            if (passenger.CurHex != null) passenger.CurHex.UnitsInHex.Remove(passenger);
            //Add passenger to new ocean hex
            if (!hex.UnitsInHex.Contains(passenger)) hex.UnitsInHex.Add(passenger);

            passenger.CurHex = hex;
            passenger.CurPos = hex.Pos;
        }
        if (faction == gameMgr.PlayerFaction && hex.X == GameManager.WIDTH - 1)
            EuropeManager.instance.QuestionGoToEurope(this);
        gameMgr.CheckUnmetFaction(this);
    }
}
