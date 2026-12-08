using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Bunny Sky/Localization Table")]
public class LocalizationTable : ScriptableObject
{
    public List<LocalizedEntry> entries;
}

[System.Serializable]
public class LocalizedEntry
{
    public string key;
    public string english;
    public string russian;
    public string kazakh;

    public string Text(int language)
    {
        if (language == 1) return russian;
        if (language == 2) return kazakh;
        return english;
    }
}
