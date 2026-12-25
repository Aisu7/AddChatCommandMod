/*

namespace AddChatCommandMod.ExGameSettings;

public static class Options
{
    [ExGameSettingsBool("AddChatCommandModSettings"), true, parentName: nameof(ExGameSettings)]
    public static bool AddChatCommandModSettings;
    
    [ExGameSettingsByte("MaxPlayer"), 15, parentName: nameof(AddChatCommandModSettings)]
    public static byte MaxPlayer;
    
    [ExGameSettingsBool("AutoHaison"), true, parentName: nameof(AddChatCommandModSettings)]
    public static bool AutoHaison;
    [ExGameSettingsList("AutoHaisonList"), 0, parentName: nameof(AddChatCommandModSettings)]
    public static List AutoHaisonList;
    [ExGameSettingsEnum("ObserveUntil"), None, parentName: nameof(AutoHaisonList)]
    public static ObserveUntil ObserveUntil;
    [ExGameSettingsBool("OnlyAlive"), true, parentName: nameof(ObserveUntil)]
    public static bool OnlyAlive;
    [ExGameSettingsByte("TriggerNumOfPlayer"), 2, parentName: nameof(ObserveUntil)]
    public static byte TriggerNumOfPlayer;
    enum ObserveUntil
    {
        None,
        IntroCutsceneEnd,
        OnFiestMeetingEnd,
        AllTime,
    }

    [ExGameSettingsBool("ChatTranslate"), false, parentName: nameof(AddChatCommandModSettings)]
    public static bool ChatTranslaten
    [ExGameSettingsEnum("DefaultLanguage"), Japanese, parentName: nameof(ChatTranslate)]
    public static DefaultLanguage DefaultLanguage;
    enum DefaultLanguage
    {
        Japanese,
        English,
        Chinese
    }
}

enum Category
{
    Lobby,
    InGame,
    //ChatCommand,
    User
    
}
*/
