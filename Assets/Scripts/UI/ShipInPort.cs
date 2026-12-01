using UnityEngine;
using UnityEngine.EventSystems;

public class ShipInPort : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private UnityEngine.UI.Image unitImage;
    [SerializeField] private UnityEngine.UI.Outline selectionOutline;
    [SerializeField] private NavalUnit navalUnit;
    public NavalUnit NavalUnit => navalUnit;
    private bool transit;
    public void UpdateTurnText(int turns)
    {
        transit = turns > 0;
        if (!transit) return;
        var obj = new GameObject("TurnText", typeof(RectTransform), typeof(TMPro.TextMeshProUGUI));
        obj.transform.SetParent(transform, false);
        var r = (RectTransform)obj.transform; r.anchoredPosition = new Vector2(0,-38); r.sizeDelta = new Vector2(88,42);
        var text = obj.GetComponent<TMPro.TextMeshProUGUI>(); text.text = $"{turns} turn(s)"; text.fontSize = 17;
        text.alignment = TMPro.TextAlignmentOptions.Center; text.color = new Color(1,.85f,.45f); text.raycastTarget = false;
        selectionOutline.enabled = false;
    }

    public void UnitInit(NavalUnit ship)
    {
        navalUnit = ship;
        unitImage.sprite = ship.UnitSprite.sprite;
        RefreshSelection();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!transit && eventData.button == PointerEventData.InputButton.Left)
            UIManager.instance.SetupCargoSlot(navalUnit);
    }

    public void RefreshSelection()
    {
        selectionOutline.enabled = !transit && navalUnit == UIManager.instance.SelectedShip;
    }
}
