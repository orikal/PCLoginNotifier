using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows.Forms;

internal static class Program
{
    [STAThread] // Single-threaded apartment is required for Windows Forms applications
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new HiddenContext());
    }
}
/* The HiddenContext class is responsible for monitoring session events
   and sending email alerts when the computer is accessed.
   It also handles application startup to send an initial alert.
   The class ensures that alerts are not sent too frequently by implementing a cooldown mechanism.
   Additionally, it manages resources properly by unsubscribing from events when disposed.
*/
public class HiddenContext : ApplicationContext
{
    private DateTime _lastAlertTime = DateTime.MinValue; // Cooldown period to prevent spamming alerts
    private readonly TimeSpan _cooldown = TimeSpan.FromSeconds(60);

    public HiddenContext()
    {
        LogService.Write("Application started.");
        // Subscribe to session switch events to detect when the user unlocks the computer
        SystemEvents.SessionSwitch += OnSessionSwitch;

        // Send alert immediately on application startup
        ThreadPool.QueueUserWorkItem(_ =>
        {
            try
            {
                Thread.Sleep(8000); // give Windows/network/camera time to be ready
                TrySendAlert("ApplicationStartup");
            }
            catch (Exception ex)
            {
                LogService.Write("Startup alert failed: " + ex.ToString());
            }
        });
    }

    // Event handler for session switch events
    private void OnSessionSwitch(object? sender, SessionSwitchEventArgs e)
    {
        try
        {
            LogService.Write($"Session event detected: {e.Reason}");

            if (e.Reason == SessionSwitchReason.SessionUnlock)
            {
                TrySendAlert(e.Reason.ToString());
            }
        }
        catch (Exception ex)
        {
            LogService.Write("Error during session event handling: " + ex.ToString());
        }
    }

    private void TrySendAlert(string reason)
    {
        // Check if the cooldown period has passed since the last alert
        if (DateTime.Now - _lastAlertTime < _cooldown)
        {
            LogService.Write("Alert skipped because of cooldown.");
            return;
        }

        string basePath = AppDomain.CurrentDomain.BaseDirectory;
        string cameraPath = Path.Combine(basePath, "Capture", "AutoPhotoApp.exe");

        if (!File.Exists(cameraPath))
            throw new FileNotFoundException("Camera app not found.", cameraPath);

        DateTime beforeCapture = DateTime.Now;

        var process = Process.Start(new ProcessStartInfo
        {
            FileName = cameraPath,
            UseShellExecute = true,
            WorkingDirectory = Path.GetDirectoryName(cameraPath)
        });

        if (process == null)
            throw new Exception("Failed to start camera process.");

        EmailService.SendAlert(reason, beforeCapture);

        _lastAlertTime = DateTime.Now;
        LogService.Write("Alert email sent successfully.");
    }

    protected override void Dispose(bool disposing)
    {
        // Unsubscribe from session events to prevent memory leaks
        SystemEvents.SessionSwitch -= OnSessionSwitch;
        // Call base dispose to clean up resources
        base.Dispose(disposing);
    }
}