using UnityEngine;
using TMPro;

public class LocalizedText : MonoBehaviour
{
    public string key;

    void OnEnable()
    {
        Localization.Changed += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        Localization.Changed -= Refresh;
    }

    void Refresh()
    {
        GetComponent<TextMeshProUGUI>().text = Localization.Get(key);
    }
}
