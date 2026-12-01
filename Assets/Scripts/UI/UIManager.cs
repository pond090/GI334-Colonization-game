using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject townPanel;
    public GameObject TownPanel { get => townPanel; set => townPanel = value; }
    public bool IsTownOpen => townPanel != null && townPanel.activeSelf;
    [SerializeField] private TerrainSlot centerSlot;
    [SerializeField] private TerrainSlot[] areaSlots;
    [SerializeField] private GameObject unitDragPrefab;
    [SerializeField] private GameObject outsideTownParent;
    [SerializeField] private GameObject yieldIconPrefab;
    public GameObject YieldIconPrefab => yieldIconPrefab;
    [SerializeField] private List<GameObject> allUnitDrags = new List<GameObject>();
    public List<GameObject> AllUnitDrags { get => allUnitDrags; set => allUnitDrags = value; }

    [Header("Week 7: profession selection")]
    [SerializeField] private TerrainSlot currentSlot;
    [SerializeField] private GameObject blockImage;
    [SerializeField] private GameObject professionPanel;
    [SerializeField] private TMP_Text labelQuestionText;
    [SerializeField] private TMP_Text[] btnYieldTexts = new TMP_Text[8];
    [SerializeField] private UnityEngine.UI.Image[] btnProductImages = new UnityEngine.UI.Image[8];
    [Header("Week 7: food per turn")]
    [SerializeField] private Transform foodParent;
    [SerializeField] private TMP_Text foodText;
    [SerializeField] private TMP_Text townTitleText;
    [SerializeField] private TMP_Text turnText;
    [SerializeField] private List<GameObject> foodIconList = new List<GameObject>();

    public static UIManager instance;
    private bool escapeHeld;
    private void Awake() { instance = this; }
    private void Update()
    {
        bool pressed = Keyboard.current != null && Keyboard.current.escapeKey.isPressed;
        bool firstPress = pressed && !escapeHeld;
        escapeHeld = pressed;
        if (!firstPress) return;
        if (DialogManager.instance != null && DialogManager.instance.IsOpen) { DialogManager.instance.HandleEscape(); return; }
        if (IsOrderOpen) { ToggleOrderPanel(false); return; }
        if (IsPurchaseOpen) { TogglePurchasePanel(false); return; }
        if (IsTrainOpen) { ToggleTrainPanel(false); return; }
        if (HasProductDrag) { CancelAllProductDrags(); return; }
        if (IsEuropeOpen) { ToggleEuropePanel(false); return; }
        if (!IsTownOpen) return;
        if (IsStockDragging) { CancelStockDrags(); return; }
        if (currentSlot != null) CancelProfession();
        else ToggleTownPanel(false);
    }

    public void SetupHexSlots(Hex centerHex, Hex[] aroundHexes)
    {
        centerSlot.HexSlotInit(centerHex);
        centerHex.YieldID = 0;
        for (int i = 0; i < areaSlots.Length; i++)
            areaSlots[i].HexSlotInit(i < aroundHexes.Length ? aroundHexes[i] : null);
    }

    private void DestroyOldUnitDrag()
    {
        foreach (GameObject obj in allUnitDrags)
            if (obj != null) { obj.SetActive(false); Destroy(obj); }
        allUnitDrags.Clear();
    }

    private void HideUnitWorkInTown(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
            if (unit.UnitStatus == UnitStatus.WorkInField) unit.gameObject.SetActive(false);
    }

    public void SetupUnitDragOutsideTown(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitType != UnitType.Land || (unit.UnitStatus != UnitStatus.None && unit.UnitStatus != UnitStatus.ToBoard) ||
                unit.Faction != GameManager.instance.PlayerFaction) continue;
            GameObject obj = Instantiate(unitDragPrefab, outsideTownParent.transform);
            allUnitDrags.Add(obj);
            obj.GetComponent<UnitDrag>().UnitInit((LandUnit)unit);
        }
    }

    public void SetupUnitDragWorkingInTerrain()
    {
        foreach (TerrainSlot slot in areaSlots)
        {
            if (!slot.HasOwnWorker) continue;
            GameObject obj = Instantiate(unitDragPrefab, slot.LaborParent);
            allUnitDrags.Add(obj);
            UnitDrag drag = obj.GetComponent<UnitDrag>();
            drag.UnitInit((LandUnit)slot.Hex.Labor);
            drag.IconParent = slot.LaborParent;
            drag.WorkAtNewTerrainSlot(slot);
        }
    }

    public void ToggleTownPanel(bool show)
    {
        if (!show && IsTownOpen)
        {
            ToggleOrderPanel(false);
            CancelAllProductDrags();
            DestroyAllShipIcons();
            DisableAllCargoSlots();
            if (currentSlot != null) CancelProfession();
            DestroyOldUnitDrag();
            Town town = GameManager.instance.CurTown;
            if (town != null) HideUnitWorkInTown(town.CurHex);
            GameManager manager = GameManager.instance;
            if (manager.CurUnit != null && manager.CurUnit.UnitStatus == UnitStatus.WorkInField)
            {
                manager.CurUnit = null;
                foreach (Unit unit in manager.PlayerFaction.Units)
                {
                    if (unit.CurHex == null || unit.UnitStatus == UnitStatus.WorkInField || unit.UnitStatus == UnitStatus.WorkInTown) continue;
                    manager.SelectPlayerUnit(unit);
                    break;
                }
            }
        }
        if (blockImage != null) blockImage.SetActive(false);
        if (professionPanel != null) professionPanel.SetActive(false);
        currentSlot = null;
        townPanel.SetActive(show);
    }

    public void CloseTown() { ToggleTownPanel(false); }

    public void SetupCurrentTown(Hex curHex, Hex[] aroundHexes)
    {
        DestroyOldUnitDrag();
        SetupHexSlots(curHex, aroundHexes);
        CheckShipArriveWithPassenger(curHex);
        SetupUnitDragOutsideTown(curHex);
        SetupUnitDragWorkingInTerrain();
        SetupStockSlots(curHex);
        SetupShipsInPort(curHex);
        if (townTitleText != null) townTitleText.text = "COLONY";
        if (turnText != null) turnText.text = $"TURN {GameManager.instance.GameTurn}";
        RefreshProduction();
        UpdateMoneyText();
    }

    public void RefreshProduction()
    {
        Town town = GameManager.instance.CurTown;
        if (town == null) return;
        town.RecalculateFieldProduction();
        centerSlot.RefreshYield();
        foreach (TerrainSlot slot in areaSlots) slot.RefreshYield();
        UpdateTotalFoodIcons();
        RefreshStockSlots();
    }

    public void SetupYieldInTerrain() { RefreshProduction(); }
    public void RemoveAllYieldIcons()
    {
        centerSlot.RemoveYieldIcons();
        foreach (TerrainSlot slot in areaSlots) slot.RemoveYieldIcons();
    }

    public void SelectProfession(TerrainSlot slot)
    {
        if (slot == null || !slot.HasOwnWorker) return;
        currentSlot = slot;
        labelQuestionText.text = $"Select a profession for {slot.Hex.Labor.UnitName}";
        string[] professions = { "Farmer / Fisherman", "Sugar Planter", "Tobacco Planter", "Cotton Planter",
            "Fur Trapper", "Lumberjack", "Ore Miner", "Silver Miner" };
        for (int i = 0; i < 8; i++)
        {
            ProductData data = GameManager.instance.ProductData[i];
            btnYieldTexts[i].text = $"{professions[i]}\n{slot.NormalYield[i]} {data.productName} / turn";
            if (btnProductImages.Length > i && btnProductImages[i] != null)
                btnProductImages[i].sprite = ProductIcon(i, slot.Hex);
        }
        blockImage.SetActive(true);
        professionPanel.SetActive(true);
    }

    public void SelectYield(int id)
    {
        if (currentSlot == null || id < 0 || id >= 8) return;
        TerrainSlot slot = currentSlot;
        currentSlot = null;
        slot.SelectYield(id);
        blockImage.SetActive(false);
        professionPanel.SetActive(false);
    }

    public void CancelProfession()
    {
        if (currentSlot != null && currentSlot.Hex != null)
        {
            foreach (GameObject obj in allUnitDrags)
            {
                if (obj == null) continue;
                UnitDrag drag = obj.GetComponent<UnitDrag>();
                if (drag.LandUnit != currentSlot.Hex.Labor) continue;
                drag.ReturnOutside(outsideTownParent.transform);
                break;
            }
        }
        currentSlot = null;
        blockImage.SetActive(false);
        professionPanel.SetActive(false);
    }

    public Sprite ProductIcon(int id, Hex hex = null)
    {
        ProductData[] products = GameManager.instance.ProductData;
        if (id < 0 || id >= products.Length || products[id] == null || products[id].icons == null ||
            products[id].icons.Length == 0) return null;
        int index = id == 0 && hex != null && hex.HexType == HexType.Ocean && products[id].icons.Length > 1 ? 1 : 0;
        return products[id].icons[index];
    }

    public GameObject CreateYieldIcon(Transform parent, int id, Hex hex = null)
    {
        GameObject obj = Instantiate(yieldIconPrefab, parent);
        UnityEngine.UI.Image image = obj.GetComponent<UnityEngine.UI.Image>();
        image.sprite = ProductIcon(id, hex);
        image.preserveAspect = true;
        image.raycastTarget = false;
        return obj;
    }

    public void UpdateTotalFoodIcons()
    {
        foreach (GameObject obj in foodIconList)
            if (obj != null) { obj.SetActive(false); Destroy(obj); }
        foodIconList.Clear();
        if (foodParent == null || foodText == null || GameManager.instance.CurTown == null) return;
        int food = GameManager.instance.CurTown.TotalYieldThisTurn[0];
        foodText.text = $"{food} Food / turn";
        for (int i = 0; i < food; i++) foodIconList.Add(CreateYieldIcon(foodParent, 0));
        SetupParentSpacing(food, foodParent, 64, ((RectTransform)foodParent).rect.width);
    }

    public void SetupParentSpacing(int count, Transform parent, int iconWidth, float parentWidth)
    {
        UnityEngine.UI.HorizontalLayoutGroup layout = parent.GetComponent<UnityEngine.UI.HorizontalLayoutGroup>();
        if (layout == null) return;
        float excess = count * iconWidth - parentWidth;
        layout.spacing = count > 1 && excess > 0 ? -excess / (count - 1) : 0;
    }
}
