using UnityEngine;
using UnityEngine.EventSystems;

public class Town : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (UIManager.instance != null && UIManager.instance.IsWorldInputBlocked) return;
        if (eventData.button == PointerEventData.InputButton.Left && faction == gameManager.PlayerFaction)
            gameManager.SetupCurrentTown(this);
        if (eventData.button == PointerEventData.InputButton.Right && gameManager.PlayerTurn &&
            faction == gameManager.PlayerFaction && gameManager.CurUnit != null &&
            gameManager.CheckIfHexIsAdjacent(gameManager.CurUnit.CurHex, curHex))
            gameManager.CurUnit.PrepareMoveToHex(curHex);
    }

    [SerializeField] private int[] warehouse = new int[16];
    public int[] Warehouse { get => warehouse; set => warehouse = value; }
    [SerializeField] private int[] totalYieldThisTurn = new int[16];
    public int[] TotalYieldThisTurn { get => totalYieldThisTurn; set => totalYieldThisTurn = value; }
    [SerializeField] private int crossNum;
    public int CrossNum { get => crossNum; set => crossNum = value; }
    [SerializeField] private int bellNum;
    public int BellNum { get => bellNum; set => bellNum = value; }

    public void AccumulateToWarehouse()
    {
        for (int i = 0; i < warehouse.Length; i++) warehouse[i] += totalYieldThisTurn[i];
    }

    // Rebuild from worker assignments. Opening/closing a view never adds production twice.
    public void RecalculateFieldProduction()
    {
        if (totalYieldThisTurn == null || totalYieldThisTurn.Length != 16)
            totalYieldThisTurn = new int[16];
        System.Array.Clear(totalYieldThisTurn, 0, totalYieldThisTurn.Length);
        if (curHex == null || gameManager == null) return;
        totalYieldThisTurn[0] = FieldProduction.NormalYield(curHex, 0);
        Hex[] fields = HexCalculator.GetHexAroundToArray(gameManager.AllHexes, curHex);
        foreach (Hex field in fields)
        {
            if (field == null || field.HasTown || field.Labor == null ||
                field.Labor.CurHex != curHex || field.Labor.Faction != faction) continue;
            int id = field.YieldID;
            if (id >= 0 && id < FieldProduction.RawProductCount)
                totalYieldThisTurn[id] += FieldProduction.NormalYield(field, id);
        }
    }

    [SerializeField]
    protected Faction faction;
    public Faction Faction { get { return faction; } }

    [SerializeField]
    protected int visualRange;
    public int VisualRange { get { return visualRange; } }

    [SerializeField]
    private Vector2 curPos;
    public Vector2 CurPos { get { return curPos; } set { curPos = value; } }

    [SerializeField]
    protected Hex curHex;
    public Hex CurHex { get { return curHex; } set { curHex = value; } }

    [Header("Town")]
    [SerializeField]
    protected SpriteRenderer townSprite;
    public SpriteRenderer TownSprite { get { return townSprite; } }

    [Header("Border")]
    [SerializeField]
    protected SpriteRenderer borderSprite;

    [Header("Flag")]
    [SerializeField]
    protected SpriteRenderer flagSprite;

    [SerializeField]
    protected GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TownInit(GameManager gameMgr, Faction fact)
    {
        gameManager = gameMgr;
        faction = fact;
        flagSprite.sprite = fact.FlagIcon;
        townSprite.sprite = fact.TownIcon;
    }
}
