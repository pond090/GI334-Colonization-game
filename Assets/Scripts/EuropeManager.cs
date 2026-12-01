using System.Collections.Generic;
using UnityEngine;

public class EuropeManager : MonoBehaviour
{
    public static EuropeManager instance;
    public const int EUROPE_DISTANCE = 3;
    [SerializeField] private List<ShipInTransit> shipsToEurope = new List<ShipInTransit>();
    [SerializeField] private List<ShipInTransit> shipsFromEurope = new List<ShipInTransit>();
    [SerializeField] private List<NavalUnit> shipsInEurope = new List<NavalUnit>();
    [SerializeField] private EUStock[] europeStocks = new EUStock[16];
    [SerializeField] private List<LandUnit> landUnitsInEurope = new List<LandUnit>();
    public List<LandUnit> LandUnitsInEurope => landUnitsInEurope;
    [SerializeField] private NavalUnit curShip;
    public List<ShipInTransit> ShipsToEurope => shipsToEurope;
    public List<ShipInTransit> ShipsFromEurope => shipsFromEurope;
    public List<NavalUnit> ShipsInEurope => shipsInEurope;
    public EUStock[] EuropeStocks => europeStocks;
    public NavalUnit CurShip => curShip;
    private void Awake() { instance = this; }
    private void Start()
    {
        for (int i = 0; i < 16; i++)
        {
            ProductData data = GameManager.instance.ProductData[i];
            europeStocks[i] = new EUStock(i, data.startBid, data.startAsk, 500);
        }
    }
    public bool IsDocked(NavalUnit ship) => ship != null && ship.Faction == GameManager.instance.PlayerFaction && shipsInEurope.Contains(ship);
    public void QuestionGoToEurope(NavalUnit ship)
    {
        if (ship == null || ship.CurHex == null || ship.IsMoving || ship.Faction != GameManager.instance.PlayerFaction ||
            !GameManager.instance.PlayerTurn || DialogManager.instance.IsOpen) return;
        curShip = ship;
        DialogManager.instance.GoToEuropeQuestion();
    }
    public void AllowToGoToEurope()
    {
        NavalUnit ship = curShip; curShip = null;
        if (ship == null || ship.CurHex == null || ship.CurHex.X != GameManager.WIDTH - 1 || ship.IsMoving ||
            !GameManager.instance.PlayerTurn || ship.Faction != GameManager.instance.PlayerFaction) return;
        UIManager.instance.CheckActiveUIPanel();
        GameManager manager = GameManager.instance;
        manager.LeaveSeenFogAroundUnit(ship);
        Hex old = ship.CurHex;
        old.UnitsInHex.Remove(ship);
        foreach (LandUnit passenger in ship.Passengers)
        {
            if (passenger.CurHex != null) passenger.CurHex.UnitsInHex.Remove(passenger);
            passenger.CurHex = null;
            passenger.gameObject.SetActive(false);
        }
        shipsToEurope.Add(new ShipInTransit(ship, EUROPE_DISTANCE));
        if (manager.CurUnit == ship || (manager.CurUnit is LandUnit land && land.TransportShip == ship)) manager.CurUnit = null;
        ship.ToggleBorder(false, Color.green);
        ship.CurHex = null; ship.TargetHex = null; ship.Visible = false;
        ship.gameObject.SetActive(false);
        manager.SelectPlayerFirstUnit();
    }
    public void AllowToGoToNewWorld(NavalUnit ship)
    {
        if (!IsDocked(ship) || !GameManager.instance.PlayerTurn || !UIManager.instance.IsEuropeOpen || UIManager.instance.IsEuropeSubpanelOpen) return;
        UIManager.instance.CancelAllProductDrags();
        CheckIfPassengerInEuropeReadyToBoardShip(ship);
        shipsInEurope.Remove(ship);
        shipsFromEurope.Add(new ShipInTransit(ship, EUROPE_DISTANCE));
        UIManager.instance.RefreshEurope();
    }
    public void UpdateShipInTransitTurn()
    {
        for (int i = shipsToEurope.Count - 1; i >= 0; i--)
        {
            var voyage = shipsToEurope[i];
            if (voyage.Ship == null) { shipsToEurope.RemoveAt(i); continue; }
            if (voyage.TurnLeft > 1) { voyage.TurnLeft--; continue; }
            foreach (LandUnit unit in new List<LandUnit>(voyage.Ship.Passengers))
            {
                voyage.Ship.DisembarkPassenger(unit, null);
                if (!landUnitsInEurope.Contains(unit)) landUnitsInEurope.Add(unit);
            }
            voyage.Ship.UnitStatus = UnitStatus.Hidden;
            shipsInEurope.Add(voyage.Ship); shipsToEurope.RemoveAt(i);
        }
        for (int i = shipsFromEurope.Count - 1; i >= 0; i--)
        {
            var voyage = shipsFromEurope[i];
            if (voyage.Ship == null) { shipsFromEurope.RemoveAt(i); continue; }
            if (voyage.TurnLeft > 1) { voyage.TurnLeft--; continue; }
            GameManager.instance.CheckToGenerateShipFromEurope(voyage.Ship);
            shipsFromEurope.RemoveAt(i);
        }
    }
    // Buy/sell commit only after a valid drop, so cancelling never spends gold.
    public int Buy(NavalUnit ship, int hold, int product, int requested)
    {
        if (!IsDocked(ship) || !GameManager.instance.PlayerTurn || product < 0 || product >= 16 || requested <= 0) return 0;
        EUStock stock = europeStocks[product];
        if (stock == null) return 0;
        Faction player = GameManager.instance.PlayerFaction;
        int amount = Mathf.Min(requested, Mathf.Min(stock.Quantity, player.Money / stock.AskPrice));
        if (amount <= 0) return 0;
        int accepted = amount - ship.AddCargo(hold, new Cargo(product, amount));
        stock.Quantity -= accepted; player.Money -= accepted * stock.AskPrice;
        return accepted;
    }
    public int Sell(NavalUnit ship, int product, int amount)
    {
        if (!IsDocked(ship) || !GameManager.instance.PlayerTurn || product < 0 || product >= 16 || amount <= 0) return 0;
        EUStock stock = europeStocks[product];
        if (stock == null) return 0;
        stock.Quantity += amount;
        GameManager.instance.PlayerFaction.Money += amount * stock.BidPrice;
        return amount;
    }
    public void CheckIfPassengerInEuropeReadyToBoardShip(NavalUnit ship)
    {
        if (!IsDocked(ship)) return;
        foreach (LandUnit unit in new List<LandUnit>(landUnitsInEurope))
        {
            if (!ship.HasFreeHold) break;
            if (unit != null && unit.UnitStatus == UnitStatus.ToBoard && ship.TryBoardPassenger(unit)) landUnitsInEurope.Remove(unit);
        }
    }
    public void UpdateEuropePrice(int id, int increment) { europeStocks[id].UpdatePrice(increment); }
}
