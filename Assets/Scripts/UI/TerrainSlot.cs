using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class TerrainSlot : MonoBehaviour, IDropHandler, IPointerClickHandler
{
    [SerializeField] private Hex hex;
    public Hex Hex => hex;
    [SerializeField] private UnityEngine.UI.Image terrainImage;
    [SerializeField] private UnityEngine.UI.Image forestImage;
    [SerializeField] private UnityEngine.UI.Image townImage;
    [SerializeField] private Transform yieldParent;
    [SerializeField] private Transform laborParent;
    public Transform LaborParent => laborParent;
    [SerializeField] private int[] normalYield = new int[8];
    public int[] NormalYield { get => normalYield; set => normalYield = value; }
    [SerializeField] private int[] actualYield = new int[8];
    public int[] ActualYield { get => actualYield; set => actualYield = value; }
    [SerializeField] private bool centerHex;
    [SerializeField] private TMP_Text yieldText;
    [SerializeField] private List<GameObject> yieldIconList = new List<GameObject>();
    public List<GameObject> YieldIconList { get => yieldIconList; set => yieldIconList = value; }
    [SerializeField] private GameManager gameMgr;
    [SerializeField] private UIManager uiMgr;

    public bool HasOwnWorker => !centerHex && hex != null && hex.Labor != null &&
        GameManager.instance.CurTown != null && hex.Labor.CurHex == GameManager.instance.CurTown.CurHex &&
        hex.Labor.Faction == GameManager.instance.PlayerFaction;

    public void OnDrop(PointerEventData eventData)
    {
        if (centerHex || hex == null || hex.HasTown || hex.Labor != null ||
            eventData.pointerDrag == null) return;
        UnitDrag drag = eventData.pointerDrag.GetComponent<UnitDrag>();
        if (drag == null || !drag.IsDragging || drag.LandUnit == null || drag.LandUnit.IsMoving ||
            drag.LandUnit.Faction != GameManager.instance.PlayerFaction) return;
        drag.QuitOldTerrainSlot();
        drag.WorkAtNewTerrainSlot(this);
        drag.IconParent = laborParent;
        drag.transform.position = laborParent.position;
        drag.LandUnit.UnitStatus = UnitStatus.WorkInField;
        hex.Labor = drag.LandUnit;
        hex.YieldID = -1;
        UIManager.instance.RefreshProduction();
        UIManager.instance.SelectProfession(this);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && HasOwnWorker)
            UIManager.instance.SelectProfession(this);
    }

    public void HexSlotInit(Hex hexData)
    {
        hex = hexData;
        terrainImage.enabled = hex != null;
        forestImage.gameObject.SetActive(hex != null && hex.HasForest);
        townImage.gameObject.SetActive(hex != null && hex.HasTown);
        if (hex != null)
        {
            terrainImage.sprite = hex.TerrainSprite.sprite;
            if (hex.HasForest) forestImage.sprite = hex.ForestSprite.sprite;
            if (hex.HasTown) townImage.sprite = hex.Town.TownSprite.sprite;
        }
        SetupNormalYield();
        RemoveYieldIcons();
    }

    private void SetupNormalYield()
    {
        if (normalYield == null || normalYield.Length != 8) normalYield = new int[8];
        for (int i = 0; i < 8; i++) normalYield[i] = FieldProduction.NormalYield(hex, i);
    }

    public void SelectYield(int id)
    {
        if (!HasOwnWorker || id < 0 || id >= 8) return;
        hex.YieldID = id;
        AdjustActualYield();
    }

    public void ConvertNormalToActualYield(int id)
    {
        if (id >= 0 && id < 8) actualYield[id] = normalYield[id];
    }

    public void AdjustActualYield() { UIManager.instance.RefreshProduction(); }

    // Model totals are rebuilt by Town, never decremented by destroying UI objects.
    public void ReduceTownYield() { GameManager.instance.CurTown?.RecalculateFieldProduction(); }

    public void RefreshYield()
    {
        SetupNormalYield();
        RemoveYieldIcons();
        if (hex == null || (!centerHex && !HasOwnWorker)) return;
        int id = centerHex ? 0 : hex.YieldID;
        if (id < 0 || id >= 8) return;
        ConvertNormalToActualYield(id);
        GenerateYieldIcons(id);
    }

    public GameObject GenerateYieldIcon(int id)
    {
        return UIManager.instance.CreateYieldIcon(yieldParent, id, hex);
    }

    public void GenerateYieldIcons(int id)
    {
        yieldText.text = actualYield[id].ToString();
        yieldText.gameObject.SetActive(true);
        for (int i = 0; i < actualYield[id]; i++) yieldIconList.Add(GenerateYieldIcon(id));
        UIManager.instance.SetupParentSpacing(actualYield[id], yieldParent, 64, ((RectTransform)yieldParent).rect.width);
    }

    public void RemoveYieldIcons()
    {
        foreach (GameObject obj in yieldIconList)
            if (obj != null) { obj.SetActive(false); Destroy(obj); }
        yieldIconList.Clear();
        System.Array.Clear(actualYield, 0, actualYield.Length);
        if (yieldText != null) yieldText.gameObject.SetActive(false);
    }
}
