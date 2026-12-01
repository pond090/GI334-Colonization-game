using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class GameManager
{
    [SerializeField] private Unit winner, loser;
    public bool IsCombatInProgress { get; private set; }
    public bool CanStartCombat(Unit attacker, Unit defender)
    {
        return playerTurn && !IsCombatInProgress && !UIManager.instance.IsWorldInputBlocked &&
            attacker is NavalUnit && defender is NavalUnit && attacker != defender && attacker.Faction == playerFaction &&
            defender.Faction != playerFaction && attacker.CurHex != null && defender.CurHex != null &&
            !attacker.IsMoving && !defender.IsMoving && CheckIfHexIsAdjacent(attacker.CurHex, defender.CurHex) &&
            attacker.MovePoint >= defender.CurHex.MoveCost && attacker.gameObject.activeInHierarchy && defender.gameObject.activeInHierarchy;
    }
    public void StartCombat(Unit attacker, Unit defender)
    {
        if (!CanStartCombat(attacker, defender)) return;
        UIManager.instance.CheckActiveUIPanel();
        IsCombatInProgress = true;
        defender.Faction.MetByPlayer = true; defender.Faction.AtPeaceWithPlayer = false;
        attacker.MovePoint -= defender.CurHex.MoveCost;
        attacker.TargetUnit = defender;
        attacker.TargetHex = defender.CurHex;
        CalculateCombatLogic(attacker, defender);
        StartCoroutine(ResolveNavalCombat(attacker, defender));
    }
    private void CalculateCombatLogic(Unit attacker, Unit defender)
    {
        bool attackerWins = attacker.Strength > defender.Strength || (attacker.Strength == defender.Strength && Random.Range(0, 2) == 0);
        winner = attackerWins ? attacker : defender; loser = attackerWins ? defender : attacker;
    }
    private IEnumerator ResolveNavalCombat(Unit attacker, Unit defender)
    {
        // Snapshot names before destroying the loser so the result never reads a destroyed Unity object.
        string winningName = $"{winner.Faction.Nation} {winner.UnitName}";
        string losingName = $"{loser.Faction.Nation} {loser.UnitName}";
        DialogManager.instance.CombatAnalysisInit(attacker, defender);
        yield return new WaitForSeconds(0.5f);
        DialogManager.instance.ToggleCombatPanel(true);
        yield return new WaitForSeconds(3.5f);
        DialogManager.instance.ToggleCombatPanel(false);
        attacker.TargetHex = null; attacker.TargetUnit = null;
        SetupDeadUnit(loser);
        IsCombatInProgress = false;
        if (curUnit == null) SelectPlayerFirstUnit();
        ClearDarkFogAroundEveryUnit(playerFaction);
        DialogManager.instance.ShowCombatResult(winningName, losingName);
    }
    public void SetupDeadUnit(Unit deadUnit)
    {
        if (deadUnit == null) return;
        if (deadUnit is NavalUnit ship)
        {
            foreach (LandUnit passenger in new List<LandUnit>(ship.Passengers)) RemoveUnitFromWorld(passenger);
            ship.Passengers.Clear(); ship.CargoList.Clear();
        }
        RemoveUnitFromWorld(deadUnit);
    }
    private void RemoveUnitFromWorld(Unit unit)
    {
        if (unit == null) return;
        if (curUnit == unit) curUnit = null;
        if (curAiUnit == unit) curAiUnit = null;
        if (unit.CurHex != null) unit.CurHex.UnitsInHex.Remove(unit);
        unit.Faction.Units.Remove(unit);
        foreach (Faction faction in factions)
            foreach (Unit other in faction.Units)
                if (other != null && other.TargetUnit == unit) { other.TargetUnit = null; other.TargetHex = null; }
        unit.CurHex = null; unit.gameObject.SetActive(false); Destroy(unit.gameObject);
    }
}
