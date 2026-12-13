using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using System.Runtime.CompilerServices;

namespace AddChatCommandMod;

[BepInPlugin(GUID, ModName, Version)]
public class Main : BasePlugin
{
    const string GUID = "com.aisu7.acm";
    const string ModName = "AddChatCommandMod";
    const string Version = "0.1.0";
    
    public override void Load()
    {
        ResourceManager.SetUpResources();
        Registry.RegisterCommands();

        string dynamicName = this.GetType().Name;
        var harmony = new Harmony(GUID);
 
        harmony.PatchAll();

        int patchedCount = harmony.GetPatchedMethods().Count();
        AddChatCommandModLog.LogInfo($"[Main] Harmony適用済みメソッド数: {patchedCount}");
        foreach (var m in harmony.GetPatchedMethods())
        {
            AddChatCommandModLog.LogInfo($"{dynamicName},パッチ済み: {m.DeclaringType?.Name}.{m.Name}");
        }

        AddChatCommandModLog.LogInfo("AddChatCommanderMod Loaded!");

    }
}

class ResourceManager
{
    static readonly Dictionary<string, byte[]> SavedFiles = new();
    public static void SetUpResources()
    {   
        // 全ファイル名分、nameへの代入を繰り返す
        foreach (string? name in typeof(Main).Assembly.GetManifestResourceNames())
        {
            AddChatCommandModLog.LogInfo($"Resource: {name}");
            if (name.StartsWith("AddChatCommandMod.AddChatCommandMod.Resources."))
            {
                using (Stream? stream = typeof(Main).Assembly.GetManifestResourceStream(name))
                {
                    if (stream == null)
                    {
                        AddChatCommandModLog.LogInfo(name);
                        continue;
                    }
                    string[] nameParts = name.Split(".");

                    if (nameParts.Length < 2)
                    {
                        continue;
                    }

                    string resourceName = nameParts[nameParts.Length - 2] + "." + nameParts[nameParts.Length - 1];
                    using (var memoryStream = new MemoryStream())
                    {
                        stream.CopyTo(memoryStream);
                        SavedFiles.Add(resourceName, memoryStream.ToArray());
                    }   
                }
            }
        }
    }
                                                    

    public static byte[]? GetBytes(string name, [CallerFilePath] string callerfile = "")
    {
        foreach(var file in SavedFiles)
        {
            if (file.Key.Contains(name, StringComparison.OrdinalIgnoreCase))
            {
                AddChatCommandModLog.LogInfo($"成功 : 呼び出されたファイル名: {name}を、ファイル: {callerfile}に、返り値: {file.Value}として処理しました。");
                return file.Value;
            }
        
        }
        
        AddChatCommandModLog.LogMessage($"失敗 : ファイル名: {name}はSavedFilesに保存されておらず、ファイル: {callerfile}に、返り値: nullとして処理しました。。");
        return null;
    }
}




[HarmonyPatch(typeof(ModManager),nameof(ModManager.LateUpdate))]
class ShowModStamp
{
    static void Postfix(ModManager __instance)
    {
        __instance.ShowModStamp();
    }
}
