using UnityEngine;

public static class Localization
{
    public const int LanguageCount = 3;

    public static event System.Action Changed;

    static LocalizationTable table;

    public static int Language
    {
        get { return SaveSystem.Data.language; }
    }

    public static string Get(string key)
    {
        if (table == null) table = Resources.Load<LocalizationTable>("Localization");

        foreach (LocalizedEntry entry in table.entries)
        {
            if (entry.key == key) return entry.Text(Language);
        }
        return key;
    }

    public static void NextLanguage()
    {
        SaveSystem.Data.language = (Language + 1) % LanguageCount;
        SaveSystem.Save();
        if (Changed != null) Changed();
    }
}
