using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public enum UnitType
{
    Land,
    Naval
}

public enum UnitStatus
{
    None,
    OnBoard,
    Fortified,
    Clearing,
    Building,
    WorkInField,
    WorkInTown,
    Hidden,
    ToBoard
}

public class Unit : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    protected string unitName;
    public string UnitName { get { return unitName; } }

    [SerializeField]
    protected UnitType unitType;
    public UnitType UnitType { get { return unitType; } }

    [SerializeField]
    protected UnitStatus unitStatus;
    public UnitStatus UnitStatus { get { return unitStatus; } set { unitStatus = value; } }

    [SerializeField]
    protected int strength;
    public int Strength { get { return strength; } set { strength = value; } }

    [SerializeField]
    protected int movePoint;
    public int MovePoint { get { return movePoint; } set { movePoint = value; } }

    [SerializeField]
    protected int movePointMax;
    public int MovePointMax { get { return movePointMax; } }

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

    [SerializeField]
    protected Hex targetHex;
    public Hex TargetHex { get { return targetHex; } set { targetHex = value; } }

    [SerializeField]
    protected bool isMoving = false;
    public bool IsMoving { get { return isMoving; } set { isMoving = value; } }

    [SerializeField]
    protected bool visible = false;
    public bool Visible { get { return visible; } set { visible = value; } }

    [Header("Unit")]
    [SerializeField]
    protected SpriteRenderer unitSprite;
    public SpriteRenderer UnitSprite { get { return unitSprite; } }

    [Header("Flag")]
    [SerializeField]
    protected SpriteRenderer flagSprite;

    [Header("Border")]
    [SerializeField]
    protected SpriteRenderer borderSprite;

    [Header("Status")]
    [SerializeField] protected SpriteRenderer statusSprite;
    public SpriteRenderer StatusSprite => statusSprite;
    [SerializeField] private Sprite[] statusSpritesList = new Sprite[3];
    public Sprite[] StatusSpritesList => statusSpritesList;
    public void ChangeStatusIcon()
    {
        if (statusSprite == null) return;
        int index = unitStatus == UnitStatus.Clearing ? 0 : unitStatus == UnitStatus.Building ? 1 : -1;
        bool show = index >= 0 && index < statusSpritesList.Length && statusSpritesList[index] != null;
        statusSprite.gameObject.SetActive(show);
        statusSprite.sprite = show ? statusSpritesList[index] : null;
    }

    [SerializeField] protected Unit targetUnit;
    public Unit TargetUnit { get => targetUnit; set => targetUnit = value; }

    public void AttackUnit(Hex target, Unit defender)
    {
        if (defender == null || target != defender.CurHex) return;
        gameMgr.StartCombat(this, defender);
    }

    [SerializeField]
    protected GameManager gameMgr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (UIManager.instance != null && UIManager.instance.IsWorldInputBlocked) return;
        if (isMoving == true)
        {
            MoveToHex();
        }

        if (!gameMgr.PlayerTurn || Keyboard.current == null) return;
        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            if (this == gameMgr.CurUnit && curHex != null && curHex.HasTown)
            {
                if (curHex.Town != null)
                    gameMgr.SetupCurrentTown(curHex.Town);
            }
        }
    }

    public void SetupPosition(Hex hex)
    {
        curHex = hex;
        curPos = hex.Pos;
    }

    public void ToggleBorder(bool flag, Color32 color)
    {
        borderSprite.gameObject.SetActive(flag);
        borderSprite.color = color;
    }

    public void ShowHideSprite(bool flag)
    {
        unitSprite.gameObject.SetActive(flag);
        flagSprite.gameObject.SetActive(flag);
    }

    public void SetUnitToFrontLayerOrder()
    {
        unitSprite.sortingOrder = 5;
        flagSprite.sortingOrder = 6;
    }

    public void SetUnitToNormalLayerOrder()
    {
        unitSprite.sortingOrder = 2;
        flagSprite.sortingOrder = 3;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!gameMgr.PlayerTurn) return;
        if (UIManager.instance != null && UIManager.instance.IsWorldInputBlocked) return;
        //Debug.Log("Mouse Click");
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (faction == gameMgr.PlayerFaction)
            {
                gameMgr.SelectPlayerUnit(this);
            }
        }

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (gameMgr.CurUnit == null) return;
            if (gameMgr.CheckIfHexIsAdjacent(gameMgr.CurUnit.CurHex, curHex))
            {
                if (faction == gameMgr.PlayerFaction)//same side unit
                    gameMgr.CurUnit.PrepareMoveToHex(curHex);
                else//diff side unit
                    gameMgr.CurUnit.AttackUnit(curHex, this);
            }
        }
    }

    public virtual void PrepareMoveToHex(Hex target) //Begin to move by RC or AI auto movement
    {
        if (curHex == null || target == null || isMoving || !gameMgr.CheckIfHexIsAdjacent(curHex, target)) return;
        if (unitStatus == UnitStatus.WorkInField || unitStatus == UnitStatus.WorkInTown ||
            unitStatus == UnitStatus.Building || unitStatus == UnitStatus.Clearing || unitStatus == UnitStatus.Hidden || unitStatus == UnitStatus.ToBoard) return;
        //Debug.Log($"MoveCost-{target.MoveCost}");
        //Debug.Log($"UnitMovementP-{movePoint}");

        if (target.MoveCost > movePoint)
            return;

        isMoving = true;
        targetHex = target;
        //Debug.Log($"Target Pos:{targetHex.transform.position.x},{targetHex.transform.position.y}");

        if (faction == gameMgr.PlayerFaction)
            gameMgr.LeaveSeenFogAroundUnit(this);
    }

    protected virtual void StayOnHex(Hex targetHex)
    {
        //Old Hex
        curHex.UnitsInHex.Remove(this);

        isMoving = false;
        curHex = targetHex;
        this.targetHex = null;
        transform.position = curHex.transform.position; //confirm position to match this hex

        //New Hex
        if (!curHex.UnitsInHex.Contains(this)) curHex.UnitsInHex.Add(this);

        if (faction == gameMgr.PlayerFaction)
        {
            gameMgr.HideOtherLandUnits(this);
            gameMgr.ClearDarkFogAroundUnit(this);
            ToggleBorder(true, Color.green);
        }
    }

    private void MoveToHex()
    {
        ToggleBorder(false, Color.green);
        //Debug.Log($"CurPos-{curPos.x}:{curPos.y}");
        //Debug.Log(targetHex);

        transform.position = Vector2.MoveTowards(curPos, targetHex.transform.position, 4 * Time.deltaTime);
        curPos = transform.position;

        if (curPos == targetHex.Pos) //Reach Destination
        {
            movePoint -= targetHex.MoveCost;
            StayOnHex(targetHex);

            if (faction == gameMgr.PlayerFaction)
                gameMgr.ClearDarkFogAroundEveryUnit(faction);
        }
    }
}
