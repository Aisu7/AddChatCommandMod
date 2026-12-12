using BepInEx.Logging;
using System.Runtime.CompilerServices;
using System;
using System.IO;

namespace AddChatCommandMod;

static class AddChatCommandModLog
{
    static ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("AddChatCommandMod");

    public static void LogInfo(object message, [CallerArgumentExpression("message")] string expression = "", [CallerFilePath] string file = "", [CallerLineNumber] int line = 0, [CallerMemberName] string member = "")
    {
        Write(Log.LogInfo, message, expression, file, line, member);
    }

    public static void LogMessage(object message, [CallerArgumentExpression("message")] string expression = "", [CallerFilePath] string file = "", [CallerLineNumber] int line = 0, [CallerMemberName] string member = "")
    {
        Write(Log.LogMessage, message, expression, file, line, member);
    }
    public static void LogWarning(object message, [CallerArgumentExpression("message")] string expression = "", [CallerFilePath] string file = "", [CallerLineNumber] int line = 0, [CallerMemberName] string member = "")
    {
        Write(Log.LogWarning, message, expression, file, line, member);
    }

    public static void LogError(object message, [CallerArgumentExpression("message")] string expression = "", [CallerFilePath] string file = "", [CallerLineNumber] int line = 0, [CallerMemberName] string member = "")
    {
        Write(Log.LogError, message, expression, file, line, member);
    }

    public static void LogDebug(object message, [CallerArgumentExpression("message")] string expression = "", [CallerFilePath] string file = "", [CallerLineNumber] int line = 0, [CallerMemberName] string member = "")
    {
        Write(Log.LogDebug, message, expression, file, line, member);
    }

    public static void LogFatal(object message, [CallerArgumentExpression("message")] string expression = "", [CallerFilePath] string file = "", [CallerLineNumber] int line = 0, [CallerMemberName] string member = "")
    {
        Write(Log.LogFatal, message, expression, file, line, member);
    }

    
    static void Write(Action<object> action, object message, string expression, string file, int line = 0, string member = "")
    {
        string className = Path.GetFileNameWithoutExtension(file);
            // "..." や $"..." や @"..." のように直接文字列リテラルで書かれた場合を判定
        bool isStringLiteral = expression.StartsWith("\"") || expression.StartsWith("$\"") || expression.StartsWith("@\"");

        // 文字列リテラルなら中身だけ、変数や式なら「変数名: 中身」にする
        string content = isStringLiteral ? $"{message}" : $"{expression}: {message}";

        action($"[{className}.{member}:{line}] {content}");
    }
}

