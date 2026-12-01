using System;
using UnityEngine;

[Serializable]
public class EUStock
{
    [SerializeField] private int id, bidPrice, askPrice, quantity;
    public int Id => id;
    public int BidPrice => bidPrice;
    public int AskPrice => askPrice;
    public int Quantity { get => quantity; set => quantity = Mathf.Max(0, value); }
    public EUStock(int id, int bid, int ask, int amount)
    { this.id = id; bidPrice = Mathf.Clamp(bid, 0, 19); askPrice = Mathf.Clamp(ask, bidPrice + 1, 20); Quantity = amount; }
    public void UpdatePrice(int increment)
    { bidPrice = Mathf.Clamp(bidPrice + increment, 0, 19); askPrice = Mathf.Clamp(askPrice + increment, bidPrice + 1, 20); }
}
