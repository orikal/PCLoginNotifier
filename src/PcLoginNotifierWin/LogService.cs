using System;
using System.IO;

public static class LogService
{
    private static readonly string LogFilePath =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "activity.log");

    public static void Write(string message)
    {
        try
        {
            string logLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            File.AppendAllText(LogFilePath, logLine + Environment.NewLine);
            File.AppendAllText(LogFilePath, "---------------------------------------------------------" + Environment.NewLine);
        }
        catch
        {
            // If logging fails, we silently ignore it to avoid crashing the main application
        }
    }
}