using BepInEx.Logging;

namespace NarratorMod;

public static class Logger
{
    private static ManualLogSource? _source;
    
    internal static void Init(ManualLogSource source) => _source = source;

    public static void Debug(object? message) => _source?.LogDebug(message);
    public static void Info(object? message) => _source?.LogInfo(message);
    public static void Message(object? message) => _source?.LogMessage(message);
    public static void Warning(object? message) => _source?.LogWarning(message);
    public static void Error(object? message) => _source?.LogError(message);
    public static void Fatal(object? message) => _source?.LogFatal(message);
}