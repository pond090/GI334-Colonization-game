using UnityEngine;

[CreateAssetMenu(fileName = "ProductData", menuName = "Scriptable Objects/ProductData")]
public class ProductData : ScriptableObject
{
    public int id;
    public string productName;
    public Sprite[] icons;
    [Range(0, 19)] public int startBid = 1;
    [Range(1, 20)] public int startAsk = 2;
}
