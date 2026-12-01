using UnityEngine;

public class NationCard : MonoBehaviour
{
    [SerializeField] private int nationId;
    [SerializeField] private SelectNation controller;
    [SerializeField] private UnityEngine.UI.Toggle toggle;

    private void OnEnable() => toggle.onValueChanged.AddListener(OnSelected);
    private void OnDisable() => toggle.onValueChanged.RemoveListener(OnSelected);
    private void OnSelected(bool selected)
    {
        if (selected && controller != null) controller.SelectEuropeNation(nationId);
    }
}
