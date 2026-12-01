using System.Collections.Generic;
using UnityEngine;

public enum HexDirection
{
    TopLeft,
    TopRight,
    Right,
    BottomRight,
    BottomLeft,
    Left
}

public static class HexCalculator
{
    public static Hex FindHexByDir(Hex center, HexDirection dir, Hex[,] hexes)
    {
        int width = GameManager.WIDTH;
        int height = GameManager.HEIGHT;

        Hex hexResult = null;

        //Debug.Log($"1. Center is: {center.X}, {center.Y} finding {dir}");

        int x = center.X;
        int y = center.Y;

        switch (dir)
        {
            case HexDirection.TopLeft:
                if ((y % 2) == 0)
                    x -= 1;
                y += 1;
                break;
            case HexDirection.TopRight:
                if ((y % 2) != 0)
                    x += 1;
                y += 1;
                break;
            case HexDirection.Right:
                x += 1;
                break;
            case HexDirection.BottomRight:
                if ((y % 2) != 0)
                    x += 1;
                y -= 1;
                break;
            case HexDirection.BottomLeft:
                if ((y % 2) == 0)
                    x -= 1;
                y -= 1;
                break;
            case HexDirection.Left:
                x -= 1;
                break;
        }
        //Debug.Log($"2.After Cal: {x}, {y}");

        if ((x < 0 || x >= width) || (y < 0 || y >= height))
            return null;

        hexResult = hexes[x, y];

        //Debug.Log($"3.Result: {hexResult.X}, {hexResult.Y}");

        return hexResult;
    }

    public static List<Hex> GetHexAround(Hex[,] hexes, Hex center)
    {
        List<Hex> hexList = new List<Hex>();

        for (int i = 0; i < 6; i++)
        {
            Hex hex = FindHexByDir(center, (HexDirection)i, hexes);

            if (hex != null)
                hexList.Add(hex);
        }
        return hexList;
    }

    public static bool CheckIfHexAroundHasTown(Hex[,] hexes, Hex center)
    {
        for (int i = 0; i < 6; i++)
        {
            Hex hex = FindHexByDir(center, (HexDirection)i, hexes);

            if (hex == null)
                continue;

            if (hex.HasTown)
                return true;
        }
        return false;
    }

    public static Hex[] GetHexAroundToArray(Hex[,] hexes, Hex center)
    {
        Hex[] hexArray = new Hex[6];

        for (int i = 0; i < 6; i++)
        {
            Hex hex = FindHexByDir(center, (HexDirection)i, hexes);
            hexArray[i] = hex;
        }
        return hexArray;
    }
    public static Faction CheckNeverMetFaction(Hex[,] hexes, Unit unit)
    {
        if (unit == null || unit.CurHex == null) return null;
        foreach (Hex hex in GetHexAround(hexes, unit.CurHex))
            foreach (Unit other in hex.UnitsInHex)
                if (other != null && other.Faction != unit.Faction && !other.Faction.MetByPlayer) return other.Faction;
        return null;
    }
    public static Faction UnMetFactionCheckForPlayer(Hex[,] hexes, Unit unit)
    {
        if (unit == null || unit.CurHex == null || unit.Faction.MetByPlayer) return null;
        foreach (Hex hex in GetHexAround(hexes, unit.CurHex))
        {
            if (hex.HasTown && hex.Town != null && hex.Town.Faction == GameManager.instance.PlayerFaction) return unit.Faction;
            foreach (Unit other in hex.UnitsInHex)
                if (other != null && other.Faction == GameManager.instance.PlayerFaction) return unit.Faction;
        }
        return null;
    }
}
