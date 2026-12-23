namespace IoTDeviceMonitor.Infrastructure;

/// <summary>All file-system locations used by the application (relative to the executable).</summary>
public static class AppPaths
{
    public static string DataDirectory { get; } = Path.Combine(AppContext.BaseDirectory, "Data");
    public static string DevicesFile { get; } = Path.Combine(DataDirectory, "devices.json");
    public static string LogFile { get; } = Path.Combine(DataDirectory, "Logs", "activity.log");
    public static string ReportsDirectory { get; } = Path.Combine(DataDirectory, "Reports");
}