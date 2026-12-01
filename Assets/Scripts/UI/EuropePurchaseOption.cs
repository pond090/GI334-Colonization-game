using TMPro;
using UnityEngine;

public class EuropePurchaseOption : MonoBehaviour
{
    [SerializeField] private bool ship;
    [SerializeField] private int unitId;
    [SerializeField] private TMP_Text nameText, priceText;
    [SerializeField] private UnityEngine.UI.Image unitImage;
    [SerializeField] private UnityEngine.UI.Button button;
    public int UnitId => unitId;
    public bool IsShip => ship;
    public void Refresh()
    {
        var game = GameManager.instance;
        if (game == null || game.PlayerFaction == null) return;
        if (ship)
        {
            var data = game.NavalUnitData[unitId];
            nameText.text = $"{data.unitName}  •  {data.cargoHoldNum} holds";
            priceText.text = $"{data.price:N0} gold"; unitImage.sprite = data.shipIcon;
            button.interactable = game.PlayerTurn && game.CheckShipPriceAndMoney(unitId);
        }
        else
        {
            var data = game.LandUnitData[unitId];
            nameText.text = data.unitName; priceText.text = $"{data.price:N0} gold"; unitImage.sprite = data.unitIcon;
            button.interactable = game.PlayerTurn && game.CheckLandUnitPriceAndMoney(unitId);
        }
    }
}
