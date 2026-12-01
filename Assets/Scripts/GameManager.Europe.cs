using UnityEngine;
public partial class GameManager
{
    [SerializeField] private int year = 1600;
    public int Year => year;
    public void CheckShipToEurope()
    {
        if (!playerTurn || DialogManager.instance.IsOpen) return;
        foreach (Unit unit in playerFaction.Units)
            if (unit is NavalUnit ship && ship.CurHex != null && ship.CurHex.X == WIDTH - 1 && !ship.IsMoving)
            { EuropeManager.instance.QuestionGoToEurope(ship); break; }
    }
    public void CheckToGenerateShipFromEurope(NavalUnit ship)
    {
        if (ship == null || ship.Faction != playerFaction) return;
        // This column is guaranteed ocean by GenerateAllHexes; preserve the existing ship and holds.
        Hex hex = allHexes[WIDTH - 2, Random.Range(0, HEIGHT)];
        ship.UnitStatus = UnitStatus.None;
        ship.SetupPosition(hex); ship.transform.position = hex.Pos;
        ship.IsMoving = false; ship.TargetHex = null; ship.MovePoint = ship.MovePointMax;
        if (!hex.UnitsInHex.Contains(ship)) hex.UnitsInHex.Add(ship);
        foreach (LandUnit passenger in ship.Passengers)
        {
            passenger.SetupPosition(hex);
            if (!hex.UnitsInHex.Contains(passenger)) hex.UnitsInHex.Add(passenger);
            passenger.gameObject.SetActive(false);
        }
        ship.gameObject.SetActive(true); ship.Visible = true;
        ClearDarkFogAroundUnit(ship);
    }
}
