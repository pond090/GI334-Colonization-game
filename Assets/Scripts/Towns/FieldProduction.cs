using UnityEngine;

/// <summary>Week 7, sections 32-34: eight raw products, before specialist bonuses.</summary>
public static class FieldProduction
{
    public const int RawProductCount = 8;
    public const int ProductCount = 16;

    public static int NormalYield(Hex hex, int productId)
    {
        if (hex == null || productId < 0 || productId >= RawProductCount)
            return 0;

        int[] yields = hex.ResourceYield;
        int amount = yields != null && productId < yields.Length ? yields[productId] : 0;
        if (productId == 4 || productId == 5)
        {
            if (!hex.HasForest) amount = 0;
        }
        else if (hex.HasForest)
        {
            amount -= 2;
        }

        if (hex.HasTown) amount = Mathf.CeilToInt(amount / 2f);
        return Mathf.Max(0, amount);
    }
}
