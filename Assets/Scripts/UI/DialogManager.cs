using System.Collections.Generic;
using UnityEngine;

public class DialogManager : MonoBehaviour
{
    public static DialogManager instance;
    [SerializeField] private GameObject navalDialog;
    [SerializeField] private DialogData toEuropeData;
    // Manual order: Naval, AI, Army, Foreign, Scout, King, Colony, Trade, Religion, Combat.
    [SerializeField] private Dialog[] dialogs = new Dialog[10];
    private enum Kind { Notice, Europe, ForeignIntro, ForeignWar, Combat }
    private class Request { public int Index; public string Text, Winner, Loser; public Kind Kind; public Faction Faction; }
    private readonly Queue<Request> pending = new Queue<Request>();
    private readonly HashSet<Faction> pendingFactions = new HashSet<Faction>();
    private Request current;
    public bool IsOpen => current != null || (GameManager.instance != null && GameManager.instance.IsCombatInProgress);
    private void Awake() { instance = this; }
    private void Enqueue(Request request) { pending.Enqueue(request); ShowNext(); }
    private void ShowNext()
    {
        if (current != null || (GameManager.instance != null && GameManager.instance.IsCombatInProgress) || pending.Count == 0) return;
        current = pending.Dequeue();
        UIManager.instance.CheckActiveUIPanel();
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        Dialog dialog = dialogs[current.Index];
        if (current.Kind == Kind.Europe) dialog.DialogInit(toEuropeData);
        else if (current.Kind == Kind.ForeignIntro)
        { GameManager.instance.CurForeignFaction = current.Faction; dialog.DialogFactionIntroInit(current.Faction); }
        else if (current.Winner != null) dialog.DialogCombatResultInit(current.Winner, current.Loser);
        else dialog.ShowNotiText(current.Text);
        dialog.gameObject.SetActive(true);
    }
    private void HideCurrent()
    {
        if (current == null) return;
        dialogs[current.Index].gameObject.SetActive(false);
        if (current.Faction != null) pendingFactions.Remove(current.Faction);
        if (current.Index == 3) GameManager.instance.CurForeignFaction = null;
        current = null;
    }
    public void CloseCurrent() { if (current == null || current.Kind != Kind.Notice) return; HideCurrent(); ShowNext(); }
    public void HandleEscape()
    {
        if (current == null) return;
        if (current.Kind == Kind.Europe) NoGoToEurope();
        else if (current.Kind == Kind.Notice || current.Kind == Kind.ForeignWar) { HideCurrent(); ShowNext(); }
        // First-contact choices and combat require their explicit outcome.
    }
    public void GoToEuropeQuestion() => Enqueue(new Request { Index = 0, Kind = Kind.Europe });
    public void YesGoToEurope()
    {
        if (current == null || current.Kind != Kind.Europe) return;
        HideCurrent(); EuropeManager.instance.AllowToGoToEurope(); ShowNext();
    }
    public void NoGoToEurope() { if (current?.Kind != Kind.Europe) return; HideCurrent(); ShowNext(); }
    public void ToggleNavalDialog(bool show) { if (!show) CloseCurrent(); }
    public void ShowCombatResult(string winner, string loser)
    {
        Enqueue(new Request { Index = 0, Kind = Kind.Notice, Winner = winner, Loser = loser });
    }
    public void CombatAnalysisInit(Unit attacker, Unit defender) { dialogs[9].DialogCombatAnalysisInit(attacker, defender); }
    public void ToggleCombatPanel(bool show)
    {
        dialogs[9].gameObject.SetActive(show);
        if (show) current = new Request { Index = 9, Kind = Kind.Combat };
        else if (current?.Index == 9) current = null;
    }
    public void QueueForeignContact(Faction faction)
    {
        if (faction == null || faction.MetByPlayer || !pendingFactions.Add(faction)) return;
        Enqueue(new Request { Index = 3, Kind = Kind.ForeignIntro, Faction = faction });
    }
    public void ToggleForeignDialog(bool show)
    {
        if (show) QueueForeignContact(GameManager.instance.CurForeignFaction);
        else if (current?.Index == 3 && current.Kind != Kind.ForeignIntro) { HideCurrent(); ShowNext(); }
    }
    public void MakePeaceWithNation(bool peace)
    {
        if (current?.Kind != Kind.ForeignIntro || current.Faction == null) return;
        Faction faction = current.Faction; faction.MetByPlayer = true; faction.AtPeaceWithPlayer = peace;
        if (peace) { HideCurrent(); ShowNext(); }
        else { current.Kind = Kind.ForeignWar; dialogs[3].ThisMeansWar(faction); }
    }
    public void AcknowledgeForeign() { if (current?.Kind != Kind.ForeignWar) return; HideCurrent(); ShowNext(); }
    private void Notice(int index, string text) => Enqueue(new Request { Index = index, Kind = Kind.Notice, Text = text });
    public void ToggleColonyDialog(bool show) { if (!show) CloseCurrent(); }
    public void ShowColonyClearLandText() => Notice(6, "Build a settlement on cleared land or hills, not ocean, forest or mountains. Press <color=#F5D780>P</color> with a Hardy Pioneer to clear forest.");
    public void ShowColonyNotEnoughToolsText(int amount) => Notice(6, $"This pioneer has <color=#F5D780>{amount} tools</color>. At least <color=#F5D780>20 tools</color> are required for this task. Tools are available from Europe or a blacksmith.");
    public void ShowColonyHasOtherTownAround() => Notice(6, "You cannot build a settlement next to another settlement or village. Choose a site farther away.");
    public void ShowColonyMustBeForest() => Notice(6, "A Hardy Pioneer can clear forest on suitable land. Select a forest tile away from ocean, hills and mountains, then press <color=#F5D780>P</color>.");
    public void ToggleKingDialog(bool show) { if (!show) CloseCurrent(); }
    public void ShowFirstKingQuestDialogText() => Notice(5, "Establish colonies and sell these raw materials to our market: <color=#F5D780>Sugar</color>, <color=#F5D780>Tobacco</color> and <color=#F5D780>Cotton</color>.");
    public void ToggleAiMoveDialog(bool show)
    {
        if (show) dialogs[1].NotiText.text = $"Year: {GameManager.instance.Year}\nAI is moving…";
        dialogs[1].gameObject.SetActive(show);
    }
}
