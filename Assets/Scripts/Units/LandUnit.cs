using UnityEngine;
using UnityEngine.InputSystem;

public enum LandUnitType
{
    FreeColonists,
    VeteranSoldiers,
    HardyPioneers,
    PlainIndians,
    TropicalIndians,
    SeasonedScouts,
    Farmers,
    Fishermen,
    Lumberjacks,
    Carpenters,
    OreMiners,
    Blacksmiths
}

public class LandUnit : Unit
{
    [SerializeField]
    private LandUnitType landUnitType;
    public LandUnitType LandUnitType { get { return landUnitType; } set { landUnitType = value; } }

    [SerializeField]
    private int toolsNum; //max 100
    public int ToolsNum { get { return toolsNum; } set { toolsNum = value; } }

    [SerializeField]
    private int musketsNum; //max 50
    public int MusketsNum { get { return musketsNum; } set { musketsNum = value; } }

    [SerializeField]
    private int horseNum; //max 50
    public int HorseNum { get { return horseNum; } set { horseNum = value; } }

    [SerializeField]
    private bool armed = false;
    public bool Armed { get { return armed; } set { armed = value; } }

    [SerializeField]
    private bool hasMusket = false;
    public bool HasMusket { get { return hasMusket; } set { hasMusket = value; } }

    [SerializeField]
    private bool hasHorse = false;
    public bool HasHorse { get { return hasHorse; } set { hasHorse = value; } }

    [SerializeField] private int transportHold = -1;
    public int TransportHold { get => transportHold; set => transportHold = value; }

    [SerializeField]
    private NavalUnit transportShip;
    public NavalUnit TransportShip { get { return transportShip; } set { transportShip = value; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    protected override void Update()
    {
        if (UIManager.instance != null && UIManager.instance.IsWorldInputBlocked) return;
        base.Update();
        if (!gameMgr.PlayerTurn || Keyboard.current == null) return;

        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            if (this == gameMgr.CurUnit)
                BuildSettlement();
        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (this == gameMgr.CurUnit)
                ClearingLand();
        }
    }

    public void UnitInit(GameManager gameMgr, Faction fact, LandUnitData data)
    {
        base.gameMgr = gameMgr;
        faction = fact;
        flagSprite.sprite = fact.ShieldIcon;

        unitName = data.unitName;
        movePointMax = data.movePointMax;
        movePoint = data.movePointMax;
        strength = data.strength;
        visualRange = data.visualRange;
        unitSprite.sprite = data.unitIcon;
        unitStatus = UnitStatus.None;

        landUnitType = data.landUnitType;
        if (landUnitType == LandUnitType.HardyPioneers)
            toolsNum = 100;

        armed = data.armed;

        hasMusket = data.hasMusket;
        if (hasMusket)
            musketsNum = 50;

        hasHorse = data.hasHorse;
        if (hasHorse)
            horseNum = 50;
    }

    private void MakeLandFall()
    {
        unitStatus = UnitStatus.None;
        gameObject.transform.parent = faction.UnitParent.transform;
        transportShip.Passengers.Remove(this);
        transportHold = -1;
        transportShip = null;
    }

    private bool CanDoPioneerWork => gameMgr.PlayerTurn && faction == gameMgr.PlayerFaction && curHex != null && !isMoving &&
        landUnitType == LandUnitType.HardyPioneers && unitStatus == UnitStatus.None &&
        !UIManager.instance.IsWorldInputBlocked;
    public void ClearingLand()
    {
        if (!CanDoPioneerWork) return;
        if (curHex.HexType == HexType.Ocean || curHex.HexType == HexType.Mountains || curHex.HexType == HexType.Hills || !curHex.HasForest)
            DialogManager.instance.ShowColonyMustBeForest();
        else if (toolsNum < 20) DialogManager.instance.ShowColonyNotEnoughToolsText(toolsNum);
        else { unitStatus = UnitStatus.Clearing; toolsNum -= 20; }
    }
    public void BuildSettlement()
    {
        if (!CanDoPioneerWork || curHex.HasTown) return;
        if (curHex.HexType == HexType.Ocean || curHex.HexType == HexType.Mountains || curHex.HasForest)
            DialogManager.instance.ShowColonyClearLandText();
        else if (toolsNum < 20) DialogManager.instance.ShowColonyNotEnoughToolsText(toolsNum);
        else if (gameMgr.CheckIfAroundHexHasTown(curHex)) DialogManager.instance.ShowColonyHasOtherTownAround();
        else { unitStatus = UnitStatus.Building; toolsNum -= 20; }
    }

    public override void PrepareMoveToHex(Hex targetHex) //Begin to move by RC or AI auto movement
    {
        if (unitStatus == UnitStatus.WorkInField || unitStatus == UnitStatus.WorkInTown ||
            unitStatus == UnitStatus.Building || unitStatus == UnitStatus.Clearing || unitStatus == UnitStatus.Hidden || unitStatus == UnitStatus.ToBoard) return;
        if (targetHex == null || isMoving || movePoint < targetHex.MoveCost ||
            !gameMgr.CheckIfHexIsAdjacent(curHex, targetHex)) return;
        if (unitStatus == UnitStatus.OnBoard && targetHex.HexType == HexType.Ocean) return;
        //Debug.Log($"{unitName}:walks");

        if (targetHex.HexType != HexType.Ocean)
        {
            base.PrepareMoveToHex(targetHex);

            if (isMoving && unitStatus == UnitStatus.OnBoard)
                MakeLandFall();
        }
        else if (gameMgr.CheckIfHexHasOurShipToBoard(targetHex, faction))
        {
            base.PrepareMoveToHex(targetHex);
        }
    }

    public void BoardingShip(NavalUnit ship)
    {
        if (ship != null) ship.TryBoardPassenger(this);
    }

    protected override void StayOnHex(Hex hex)
    {
        NavalUnit ship = hex.HexType == HexType.Ocean ? gameMgr.CheckIfHexHasOurShipToBoard(hex, faction) : null;
        if (hex.HexType == HexType.Ocean && ship == null)
        {
            // A berth can fill while this unit is walking; keep the unit safely on its previous hex.
            isMoving = false; targetHex = null;
            movePoint = Mathf.Min(movePointMax, movePoint + hex.MoveCost);
            transform.position = curHex.Pos; CurPos = curHex.Pos;
            return;
        }
        base.StayOnHex(hex);
        gameMgr.CheckUnmetFaction(this);

        if (hex.HexType != HexType.Ocean)
            return;

        //Check again if this ship can be boarded
        if (ship != null)
            BoardingShip(ship);
    }
}
