using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectNation : MonoBehaviour
{
    [SerializeField] private Sprite[] leaderSprites = new Sprite[5];
    [SerializeField] private UnityEngine.UI.Image leaderImage;
    [SerializeField] private TMP_Text nationText;
    [SerializeField] private UnityEngine.UI.Toggle[] nationCards = new UnityEngine.UI.Toggle[5];
    [SerializeField] private string nextScene = "Map01";
    [SerializeField] private int index;
    public int SelectedNation => index;

    private void Start()
    {
        SelectEuropeNation(Mathf.Clamp(Settings.playerNationId, 0, 4));
    }

    public void SelectEuropeNation(int i)
    {
        if (i < 0 || i >= 5) return;
        index = i;
        Settings.playerNationId = i;
        if (leaderImage != null && i < leaderSprites.Length) leaderImage.sprite = leaderSprites[i];
        if (nationText != null) nationText.text = ((Nation)i).ToString();
        for (int n = 0; n < nationCards.Length; n++)
            if (nationCards[n] != null) nationCards[n].SetIsOnWithoutNotify(n == i);
    }

    public void StartGame() => SceneManager.LoadScene(nextScene);
    public void BackToMainMenu() => SceneManager.LoadScene("MainMenu");
}
