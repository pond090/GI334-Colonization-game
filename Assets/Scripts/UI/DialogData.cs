using UnityEngine;
[CreateAssetMenu(menuName = "Scriptable Objects/DialogData")]
public class DialogData : ScriptableObject
{
    public Sprite advisorSprite, dialogSprite;
    [TextArea] public string question;
    public string[] answers = new string[2];
}
