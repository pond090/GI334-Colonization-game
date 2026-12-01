using UnityEngine;

public partial class NavalUnit
{
    public LandUnit GetPassengerInHold(int hold)
    {
        foreach (LandUnit passenger in passengers)
            if (passenger != null && passenger.TransportHold == hold) return passenger;
        return null;
    }
    public int FirstFreeHold
    {
        get
        {
            for (int i = 0; i < cargoHoldNum; i++)
            {
                Cargo cargo = GetCargo(i);
                if ((cargo == null || cargo.Quantity == 0) && GetPassengerInHold(i) == null) return i;
            }
            return -1;
        }
    }
    public bool HasFreeHold => FirstFreeHold >= 0;
    public bool TryBoardPassenger(LandUnit unit)
    {
        if (unit == null || unit.Faction != faction || (unit.TransportShip != null && unit.TransportShip != this)) return false;
        if (passengers.Contains(unit)) return true;
        int hold = FirstFreeHold;
        if (hold < 0) return false;
        unit.TransportHold = hold; unit.TransportShip = this;
        unit.UnitStatus = UnitStatus.OnBoard;
        if (curHex != null) unit.SetupPosition(curHex);
        else unit.CurHex = null;
        unit.transform.SetParent(passengerParent.transform, true);
        passengers.Add(unit); unit.gameObject.SetActive(false); unit.ChangeStatusIcon();
        return true;
    }
    public void DisembarkPassenger(LandUnit unit, Hex destination)
    {
        if (unit == null || !passengers.Remove(unit)) return;
        if (unit.CurHex != null) unit.CurHex.UnitsInHex.Remove(unit);
        unit.TransportShip = null; unit.TransportHold = -1;
        unit.transform.SetParent(faction.UnitParent, true);
        unit.UnitStatus = destination == null ? UnitStatus.Hidden : UnitStatus.None;
        if (destination != null)
        {
            unit.SetupPosition(destination); unit.transform.position = destination.Pos;
            if (!destination.UnitsInHex.Contains(unit)) destination.UnitsInHex.Add(unit);
        }
        else unit.CurHex = null;
        unit.gameObject.SetActive(false); unit.ChangeStatusIcon();
    }
}
