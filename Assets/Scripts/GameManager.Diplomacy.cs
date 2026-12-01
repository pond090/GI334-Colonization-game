using UnityEngine;
public partial class GameManager
{
    [SerializeField] private Faction curForeignFaction;
    public Faction CurForeignFaction { get => curForeignFaction; set => curForeignFaction = value; }
    public void ShowFirstKingDialogText() => DialogManager.instance.ShowFirstKingQuestDialogText();
    public bool CheckIfAroundHexHasTown(Hex hex) => hex != null && HexCalculator.CheckIfHexAroundHasTown(allHexes, hex);
    public void CheckUnmetFaction(Unit unit)
    {
        if (unit == null || unit.CurHex == null || unit.UnitStatus == UnitStatus.OnBoard) return;
        if (unit.Faction == playerFaction)
        {
            // Queue every new neighbor, rather than overwriting an existing first-contact conversation.
            foreach (Hex hex in HexCalculator.GetHexAround(allHexes, unit.CurHex))
            {
                if (hex.HasTown && hex.Town != null && hex.Town.Faction != playerFaction)
                    DialogManager.instance.QueueForeignContact(hex.Town.Faction);
                foreach (Unit other in hex.UnitsInHex)
                    if (other != null && other.Faction != playerFaction) DialogManager.instance.QueueForeignContact(other.Faction);
            }
        }
        else if (!unit.Faction.MetByPlayer && HexCalculator.UnMetFactionCheckForPlayer(allHexes, unit) != null)
            DialogManager.instance.QueueForeignContact(unit.Faction);
    }
}
