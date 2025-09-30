using log4net;
using Terraria;
using Terraria.ModLoader;
namespace CursedAscension;

public enum LogLevel
{
    everything,
    debug,
    info,
    warning,
    player,
    none
}

public static class InGameLog
{
    public static LogLevel CurrentLogLevel = LogLevel.info;

    public static void Write(string text, LogLevel logLevel = LogLevel.info)
    {
        if (logLevel <= CurrentLogLevel)
        {
            Main.NewText(text);
        }
    }

    public static void Debug(string text)
    {
        if (CurrentLogLevel <= LogLevel.debug)
        {
            Main.NewText(text);
        }
    }

    public static void Info(string text)
    {
        if (CurrentLogLevel <= LogLevel.info)
        {
            Main.NewText(text);
        }
    }

    public static void Warn(string text)
    {
        if (CurrentLogLevel <= LogLevel.warning)
        {
            Main.NewText(text);
        }
    }
}

public static class TMLLog
{
    public static LogLevel CurrentLogLevel = LogLevel.info;
    static ILog tmiLog = Logging.PublicLogger;

    public static void Debug(string text)
    {
        if (tmiLog.IsDebugEnabled)
        {
            if (CurrentLogLevel <= LogLevel.debug)
            {
                tmiLog.Debug(text);
            }
        }

    }

    public static void Info(string text)
    {
        if (tmiLog.IsInfoEnabled)
        {
            if (CurrentLogLevel <= LogLevel.info)
            {
                tmiLog.Info(text);
            }
        }

    }
}