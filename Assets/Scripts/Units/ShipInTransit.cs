using System;
using UnityEngine;

[Serializable]
public class ShipInTransit
{
    [SerializeField] private NavalUnit ship;
    [SerializeField] private int turnLeft;
    public NavalUnit Ship => ship;
    public int TurnLeft { get => turnLeft; set => turnLeft = Mathf.Max(1, value); }
    public ShipInTransit(NavalUnit ship, int turns) { this.ship = ship; TurnLeft = turns; }
}
