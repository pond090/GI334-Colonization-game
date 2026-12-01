using TMPro;
using UnityEngine;
public class DialogManager : MonoBehaviour
{
    public static DialogManager instance;
    [SerializeField] private GameObject navalDialog;
    [SerializeField] private DialogData toEuropeData;
    [SerializeField] private TMP_Text questionText, yesText, noText;
    [SerializeField] private UnityEngine.UI.Image advisorImage, dialogImage;
    public bool IsOpen => navalDialog != null && navalDialog.activeSelf;
    private void Awake() { instance = this; }
    public void GoToEuropeQuestion()
    {
        UIManager.instance.CheckActiveUIPanel();
        questionText.text = toEuropeData.question;
        yesText.text = toEuropeData.answers[0]; noText.text = toEuropeData.answers[1];
        advisorImage.sprite = toEuropeData.advisorSprite; dialogImage.sprite = toEuropeData.dialogSprite;
        navalDialog.SetActive(true);
    }
    public void YesGoToEurope() { navalDialog.SetActive(false); EuropeManager.instance.AllowToGoToEurope(); }
    public void NoGoToEurope() { navalDialog.SetActive(false); }
}
