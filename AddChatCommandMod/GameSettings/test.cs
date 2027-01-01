
using System.ComponentModel;
using Epic.OnlineServices.RTC;

namespace AddChatCommandMod;

[AttributeUsage(AttributeTargets.Field)]
public sealed class ExGameSettingsBoolAttribute : Attribute
{
    public string OptionName {get;}
    public bool DefaultValue {get;}
    public string? ParentName {get;}
    public string? TranslationKey {get;}

    public ExGameSettingsBoolAttribute(string optionName, bool defaultValue, string? parentName = null, string? translationKey = null)
    {
        OptionName = optionName;
        DefaultValue = defaultValue;
        ParentName = parentName;
        TranslationKey = translationKey ?? optionName;
    }
}

[AttributeUsage(AttributeTargets.Field)]
public sealed class ExGameSettingsByteAttribute : Attribute
{
    public string OptionName {get;}
    public byte DefaultValue {get;}
    public string? ParentName {get;}
    public string? TranslationKey {get;}

    public ExGameSettingsByteAttribute(string optionName, byte defaultValue, string? parentName = null, string? translationKey = null)
    {
        OptionName = optionName;
        DefaultValue = defaultValue;
        ParentName = parentName;
        TranslationKey = translationKey ?? optionName;
    }
}

[AttributeUsage(AttributeTargets.Field)]
public sealed class ExGameSettingsEnumAttribute : Attribute
{
    public string OptionName {get;}
    public object DefaultValue {get;}
    public string? ParentName {get;}
    public string? TranslationKey {get;}

    public ExGameSettingsEnumAttribute(string optionName, object defaultValue, string? parentName = null, string? translationKey = null)
    {
        
        ExGameSettings.optionName .GetType != optionName.GetType)

        OptionName = optionName;
        DefaultValue = defaultValue;
        ParentName = parentName;
        TranslationKey = translationKey ?? optionName;
    }
}


public static class ExGameSettings
{
    [ExGameSettingsBool("AddChatCommandModSettings", true, parentName: nameof(ExGameSettings))]
    public static bool AddChatCommandModSettings;
    
    [ExGameSettingsByte("MaxPlayer", 15, parentName: nameof(AddChatCommandModSettings))]
    public static byte MaxPlayer;
    
    [ExGameSettingsBool("AutoHaison", true, parentName: nameof(AddChatCommandModSettings))]
    public static bool AutoHaison;
    [ExGameSettingsList("AutoHaisonList", 0, parentName: nameof(AddChatCommandModSettings))]
    public static List AutoHaisonList;
    [ExGameSettingsEnum("ObserveUntil", None, parentName: nameof(AutoHaisonList))]
    public static ObserveUntil ObserveUntil;
    [ExGameSettingsBool("OnlyAlive", true, parentName: nameof(ObserveUntil))]
    public static bool OnlyAlive;
    [ExGameSettingsByte("TriggerNumOfPlayer", 2, parentName: nameof(ObserveUntil))]
    public static byte TriggerNumOfPlayer;
    enum ObserveUntil
    {
        None,
        IntroCutsceneEnd,
        OnFiestMeetingEnd,
        AllTime,
    }

    [ExGameSettingsBool("ChatTranslate", false, parentName: nameof(AddChatCommandModSettings))]
    public static bool ChatTranslate;
    [ExGameSettingsEnum("DefaultLanguage", Japanese, parentName: nameof(ChatTranslate))]
    public static DefaultLanguage DefaultLanguage;
    private enum DefaultLanguage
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
    ChatCommand,
    User 
}

