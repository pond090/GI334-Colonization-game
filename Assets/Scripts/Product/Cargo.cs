using UnityEngine;

[System.Serializable]
public class Cargo
{
    [SerializeField] private int productId;
    public int ProductID { get => productId; set => productId = value; }
    [SerializeField] private int quantity;
    public int Quantity { get => quantity; set => quantity = value; }
    public Cargo(int id, int q) { productId = id; quantity = q; }
}
