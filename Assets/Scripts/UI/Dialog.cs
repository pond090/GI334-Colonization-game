using TMPro;
using UnityEngine;

public class Dialog : MonoBehaviour
{
    [SerializeField] private TMP_Text notiText, titleText, yesText, noText, okayText;
    [SerializeField] private UnityEngine.UI.Button btnYes, btnNo, btnOkay;
    [SerializeField] private UnityEngine.UI.Image charImage, attackerFactionImage, defenderFactionImage;
    [SerializeField] private UnityEngine.UI.Image[] attackerImage = new UnityEngine.UI.Image[3];
    [SerializeField] private UnityEngine.UI.Image[] defenderImage = new UnityEngine.UI.Image[3];
    [SerializeField] private TMP_Text[] attackerNameText = new TMP_Text[3], attackerStrText = new TMP_Text[3];
    [SerializeField] private TMP_Text[] defenderNameText = new TMP_Text[3], defenderStrText = new TMP_Text[3];
    private Sprite defaultPortrait;
    public TMP_Text NotiText => notiText;
    private void Awake() { if (charImage != null) defaultPortrait = charImage.sprite; }
    private void Buttons(bool choice)
    {
        if (btnYes != null) btnYes.gameObject.SetActive(choice);
        if (btnNo != null) btnNo.gameObject.SetActive(choice);
        if (btnOkay != null) btnOkay.gameObject.SetActive(!choice);
        if (okayText != null) okayText.text = "Okay";
    }
    public void ShowNotiText(string text)
    {
        if (charImage != null && defaultPortrait != null) charImage.sprite = defaultPortrait;
        if (notiText != null) notiText.text = text;
        Buttons(false);
    }
    public void DialogInit(DialogData data)
    {
        if (titleText != null) titleText.text = "THE HIGH SEAS";
        if (notiText != null) notiText.text = data.question;
        if (charImage != null) charImage.sprite = data.advisorSprite;
        yesText.text = data.answers[0]; noText.text = data.answers[1]; Buttons(true);
    }
    public void DialogFactionIntroInit(Faction faction)
    {
        if (charImage != null) charImage.sprite = faction.LeaderSprite;
        if (titleText != null) titleText.text = $"FIRST CONTACT • {faction.Nation}";
        notiText.text = faction.IsEuropean
            ? $"Greetings from <color=#F5D780>{faction.Nation}</color>. We have claimed land in the name of our King. We propose a <color=#F5D780>peace treaty</color>. Do you agree?"
            : $"The <color=#F5D780>{faction.Nation}</color> tribe welcomes you. We offer the land you now occupy as a gift of friendship. Will you accept our treaty and live with us in peace?";
        yesText.text = "Yes, let us live in peace."; noText.text = "No, we will not accept this treaty."; Buttons(true);
    }
    public void ThisMeansWar(Faction faction)
    {
        notiText.text = faction.IsEuropean ? $"We are now at war with <color=#F5D780>{faction.Nation}</color>. We shall meet on the battlefield!"
            : $"The <color=#F5D780>{faction.Nation}</color> tribe considers this a declaration of war. Prepare for battle!";
        Buttons(false);
    }
    public void DialogCombatAnalysisInit(Unit attacker, Unit defender)
    {
        attackerFactionImage.sprite = attacker.Faction.ShieldIcon; defenderFactionImage.sprite = defender.Faction.ShieldIcon;
        FillSide(attacker, attackerImage, attackerNameText, attackerStrText);
        FillSide(defender, defenderImage, defenderNameText, defenderStrText);
        if (notiText != null) notiText.text = "Naval engagement in progress…";
    }
    private void FillSide(Unit unit, UnityEngine.UI.Image[] images, TMP_Text[] names, TMP_Text[] strengths)
    {
        for (int i = 0; i < images.Length; i++)
        {
            bool present = i == 0;
            images[i].enabled = present;
            if (present) images[i].sprite = unit.UnitSprite.sprite;
            names[i].text = present ? $"{unit.Faction.Nation}\n{unit.UnitName}" : "—";
            strengths[i].text = present ? $"Strength  {unit.Strength}" : "";
        }
    }
    public void DialogCombatResultInit(string winner, string loser)
    {
        ShowNotiText($"<color=#F5D780>{winner}</color> defeats <color=#F5D780>{loser}</color>.\nThe defeated ship, its cargo and passengers have been lost.");
        if (titleText != null) titleText.text = "NAVAL COMBAT REPORT";
    }
}
