using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.UI;

/// <summary>Presentation helpers: coloured messages and the device table.</summary>
public static class ConsoleUi
{
    public static void Header(string title)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"=== {title} ===");
        Console.ResetColor();
    }

    public static void Success(string message) => WriteColour(message, ConsoleColor.Green);
    public static void Warn(string message) => WriteColour(message, ConsoleColor.Yellow);
    public static void Error(string message) => WriteColour(message, ConsoleColor.Red);
    public static void Info(string message) => Console.WriteLine(message);

    public static void PauseForKey()
    {
        Console.WriteLine();
        Console.Write("Press Enter to continue...");
        if (Console.ReadLine() == null) throw new Exceptions.EndOfInputException();
    }

    public static void PrintDevices(IReadOnlyList<Device> devices)
    {
        if (devices.Count == 0)
        {
            Warn("No devices to display.");
            return;
        }

        Console.WriteLine($"{"ID",-10}{"Type",-9}{"Name",-26}{"IP Address",-16}{"Status",-13}{"Last Updated",-17}Details");
        Console.WriteLine(new string('-', 105));
        foreach (var d in devices)
        {
            Console.Write($"{d.Id,-10}{d.Type,-9}{Truncate(d.Name, 24),-26}{d.IpAddress,-16}");
            Console.ForegroundColor = StatusColour(d.Status);
            Console.Write($"{d.Status,-13}");
            Console.ResetColor();
            Console.WriteLine($"{d.LastUpdated:yyyy-MM-dd HH:mm}  {d.Details}{(d.IsCritical ? "  [CRITICAL]" : "")}");
        }
        Console.WriteLine($"({devices.Count} device(s))");
    }

    public static void PrintDevice(Device d)
    {
        Console.WriteLine($"  ID          : {d.Id}");
        Console.WriteLine($"  Type        : {d.Type}{(d.IsCritical ? " (critical)" : "")}");
        Console.WriteLine($"  Name        : {d.Name}");
        Console.WriteLine($"  IP Address  : {d.IpAddress}");
        Console.WriteLine($"  Status      : {d.Status}");
        Console.WriteLine($"  {d.Details}");
        Console.WriteLine($"  Registered  : {d.RegisteredAt:yyyy-MM-dd HH:mm}");
        Console.WriteLine($"  Last updated: {d.LastUpdated:yyyy-MM-dd HH:mm}");
    }

    private static ConsoleColor StatusColour(DeviceStatus status) => status switch
    {
        DeviceStatus.Online => ConsoleColor.Green,
        DeviceStatus.Maintenance => ConsoleColor.Yellow,
        _ => ConsoleColor.Red
    };

    private static string Truncate(string text, int max) => text.Length <= max ? text : text[..(max - 1)] + "~";

    private static void WriteColour(string message, ConsoleColor colour)
    {
        Console.ForegroundColor = colour;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}