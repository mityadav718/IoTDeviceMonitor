using System.Diagnostics;
using IoTDeviceMonitor.Algorithms;
using IoTDeviceMonitor.Exceptions;
using IoTDeviceMonitor.Factories;
using IoTDeviceMonitor.Infrastructure;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.Strategies;
using IoTDeviceMonitor.Validation;

namespace IoTDeviceMonitor.UI;

/// <summary>
/// The console user interface. It only collects input and displays output - all rules live in the
/// services - which keeps Program.cs tiny and the business logic unit-testable.
/// </summary>
public sealed class ConsoleMenu
{
    private sealed record MenuItem(string Key, string Label, Action Action);

    private readonly DeviceManager _manager;
    private readonly ReportService _reports;
    private readonly IAppLogger _logger;
    private readonly string _logFilePath;
    private readonly List<MenuItem> _items;

    public ConsoleMenu(DeviceManager manager, ReportService reports, IAppLogger logger, string logFilePath)
    {
        _manager = manager;
        _reports = reports;
        _logger = logger;
        _logFilePath = logFilePath;

        _items = new List<MenuItem>
        {
            new("1", "Add a device", AddDevice),
            new("2", "View all devices", ViewAll),
            new("3", "Update device status", UpdateStatus),
            new("4", "Update device name / IP address", UpdateDetails),
            new("5", "Remove a device", RemoveDevice),
            new("6", "Search devices", SearchMenu),
            new("7", "Sort devices", SortMenu),
            new("8", "Export system health report (TXT + CSV)", ExportReport),
            new("9", "Sorting algorithm comparison (benchmark)", RunBenchmark),
            new("10", "Save data now", SaveNow),
            new("11", "Reload data from file", Reload),
            new("12", "View recent activity log", ViewLog),
            new("0", "Exit", () => { })
        };
    }

    /// <summary>Main loop. Returns when the user exits or input ends.</summary>
    public void Run()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("        IoT DEVICE MONITOR  v1.0");
        Console.WriteLine("========================================");

        try
        {
            while (true)
            {
                ShowMenu();
                var choice = ConsoleInput.ReadLine("Select an option: ");

                if (choice == "0")
                {
                    if (ExitApplication()) return;
                    continue;
                }

                var item = _items.FirstOrDefault(i => i.Key == choice);
                if (item == null)
                {
                    ConsoleUi.Error("Unknown option - please enter a number from the menu.");
                    continue;
                }

                ExecuteSafely(item);
            }
        }
        catch (EndOfInputException)
        {
            // Input stream closed (e.g. Ctrl+Z, piped input finished): leave cleanly.
            Console.WriteLine();
            ConsoleUi.Warn("Input ended - shutting down.");
            _logger.Info("Application closed (end of input).");
        }
    }

    private void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine($"----------- MAIN MENU ({_manager.Count} devices) -----------");
        foreach (var item in _items)
            Console.WriteLine($"  {item.Key,2}. {item.Label}");
    }

    /// <summary>Runs a menu action; expected errors become friendly messages, unexpected ones are logged. Never crashes.</summary>
    private void ExecuteSafely(MenuItem item)
    {
        try
        {
            item.Action();
        }
        catch (OperationCanceledException)
        {
            ConsoleUi.Warn("Operation cancelled.");
        }
        catch (DeviceMonitorException ex)
        {
            ConsoleUi.Error($"Error: {ex.Message}");
            _logger.Warning($"Operation '{item.Label}' failed: {ex.Message}");
        }
        catch (EndOfInputException)
        {
            throw; // handled in Run()
        }
        catch (Exception ex)
        {
            ConsoleUi.Error("An unexpected error occurred. Details were written to the log.");
            _logger.Error($"Unexpected error in '{item.Label}'.", ex);
        }
    }

    // ------------------------------------------------------------------ actions

    private void AddDevice()
    {
        ConsoleUi.Header("Add Device  (type 'cancel' at any prompt to abort)");

        var type = ConsoleInput.ReadEnum<DeviceType>("Device type:");

        var id = ConsoleInput.ReadValidated("Device ID (e.g. DEV-100): ", text =>
            DeviceValidator.ValidateId(text) ??
            (_manager.IdExists(text) ? $"ID '{text.ToUpperInvariant()}' already exists." : null));

        var name = ConsoleInput.ReadValidated("Device name: ", DeviceValidator.ValidateName);

        var ip = ConsoleInput.ReadValidated("IPv4 address (e.g. 192.168.1.50): ", text =>
            DeviceValidator.ValidateIpAddress(text) ??
            (_manager.IpExists(text) ? "that IP address is already used by another device." : null));

        var status = ConsoleInput.ReadEnum<DeviceStatus>("Initial status:");

        var detailLabel = $"{DeviceFactory.DetailLabel(type)} [default {DeviceFactory.DefaultDetail(type)}]: ";
        var detail = ConsoleInput.ReadOptional(detailLabel, text => DeviceValidator.ValidateDetail(text, "Value"));

        var device = DeviceFactory.Create(type, id, name, ip, status, detail);
        _manager.AddDevice(device);

        ConsoleUi.Success($"Device {device.Id} added and saved.");
    }

    private void ViewAll()
    {
        ConsoleUi.Header("All Devices");
        ConsoleUi.PrintDevices(_manager.Devices);
        ConsoleUi.PauseForKey();
    }

    private void UpdateStatus()
    {
        ConsoleUi.Header("Update Device Status");
        if (!HasDevices()) return;

        ConsoleUi.PrintDevices(_manager.Devices);
        var id = AskExistingId();
        var device = _manager.GetById(id);

        var newStatus = ConsoleInput.ReadEnum<DeviceStatus>($"New status for {device.Id} (currently {device.Status}):");
        if (_manager.UpdateStatus(id, newStatus))
            ConsoleUi.Success($"{device.Id} is now {newStatus}.");
        else
            ConsoleUi.Warn($"{device.Id} is already {newStatus} - nothing changed.");
    }

    private void UpdateDetails()
    {
        ConsoleUi.Header("Update Device Name / IP");
        if (!HasDevices()) return;

        ConsoleUi.PrintDevices(_manager.Devices);
        var id = AskExistingId();
        var device = _manager.GetById(id);

        Console.WriteLine("Press Enter to keep the current value.");
        var name = ConsoleInput.ReadOptional($"New name [{device.Name}]: ", DeviceValidator.ValidateName);
        var ip = ConsoleInput.ReadOptional($"New IP [{device.IpAddress}]: ", text =>
            DeviceValidator.ValidateIpAddress(text) ??
            (_manager.Devices.Any(d => d.Id != device.Id && d.IpAddress == DeviceValidator.NormalizeIpAddress(text))
                ? "that IP address is already used by another device." : null));

        if (name == null && ip == null)
        {
            ConsoleUi.Warn("Nothing to update.");
            return;
        }

        _manager.UpdateDetails(id, name, ip);
        ConsoleUi.Success($"Device {device.Id} updated.");
    }

    private void RemoveDevice()
    {
        ConsoleUi.Header("Remove Device");
        if (!HasDevices()) return;

        ConsoleUi.PrintDevices(_manager.Devices);
        var id = AskExistingId();
        var device = _manager.GetById(id);

        if (!ConsoleInput.Confirm($"Really remove {device.Id} '{device.Name}'?"))
        {
            ConsoleUi.Warn("Removal cancelled.");
            return;
        }
        _manager.RemoveDevice(id);
        ConsoleUi.Success($"Device {device.Id} removed.");
    }

    private void SearchMenu()
    {
        ConsoleUi.Header("Search Devices");
        var choice = ConsoleInput.ReadChoice("Search by:", new[]
        {
            "ID (binary search vs linear search)",
            "Name (linear search, partial match)",
            "IP address (linear search, partial match)",
            "Status (linear search / filter)"
        });

        switch (choice)
        {
            case 0: SearchById(); break;
            case 1: ShowResults(_manager.SearchByName(ConsoleInput.ReadValidated("Name contains: ", NotBlank))); break;
            case 2: ShowResults(_manager.SearchByIpAddress(ConsoleInput.ReadValidated("IP contains: ", NotBlank))); break;
            default: ShowResults(_manager.FilterByStatus(ConsoleInput.ReadEnum<DeviceStatus>("Status to find:"))); break;
        }
    }

    private void SearchById()
    {
        var id = ConsoleInput.ReadValidated("Device ID to find: ", DeviceValidator.ValidateId);

        var binary = _manager.FindByIdBinary(id);
        var linear = _manager.FindByIdLinear(id);

        if (binary.Found)
        {
            ConsoleUi.Success("Device found:");
            ConsoleUi.PrintDevice(binary.Item!);
        }
        else
        {
            ConsoleUi.Warn($"No device with ID '{id.ToUpperInvariant()}'.");
        }

        Console.WriteLine();
        Console.WriteLine($"  Binary search : {binary.Comparisons} comparison(s)  (needs sorted data, O(log n))");
        Console.WriteLine($"  Linear search : {linear.Comparisons} comparison(s)  (works on any data, O(n))");
        ConsoleUi.PauseForKey();
    }

    private void SortMenu()
    {
        ConsoleUi.Header("Sort Devices");
        if (!HasDevices()) return;

        var fieldIndex = ConsoleInput.ReadChoice("Sort by:", SortStrategies.Fields.Select(f => f.Field).ToList());

        var algorithms = Enum.GetValues<SortAlgorithmType>();
        var algorithmIndex = ConsoleInput.ReadChoice("Using algorithm:", algorithms.Select(a => a.DisplayName()).ToList());

        var strategy = SortStrategies.Create(fieldIndex, algorithms[algorithmIndex]);

        long start = Stopwatch.GetTimestamp();
        var sorted = _manager.Sort(strategy);
        var elapsed = Stopwatch.GetElapsedTime(start);

        Console.WriteLine();
        Console.WriteLine($"Sorted by {strategy.Name} in {elapsed.TotalMicroseconds:0.0} microseconds:");
        ConsoleUi.PrintDevices(sorted);
        _logger.Info($"Devices sorted: {strategy.Name}");
        ConsoleUi.PauseForKey();
    }

    private void ExportReport()
    {
        ConsoleUi.Header("Export Health Report");
        var summary = HealthSummary.Calculate(_manager.Devices);
        var paths = _reports.ExportAll(_manager.Devices);

        Console.WriteLine($"Overall health : {summary.Overall}");
        Console.WriteLine($"Online         : {summary.Online}/{summary.Total} ({summary.OnlinePercentage:0.#}%)");
        Console.WriteLine($"Offline        : {summary.Offline}");
        Console.WriteLine($"Maintenance    : {summary.Maintenance}");
        foreach (var d in summary.CriticalDevicesOffline)
            ConsoleUi.Error($"  CRITICAL device offline: {d.Id} {d.Name} ({d.IpAddress})");

        Console.WriteLine();
        foreach (var path in paths) ConsoleUi.Success($"Report written: {path}");
        ConsoleUi.PauseForKey();
    }

    private void RunBenchmark()
    {
        ConsoleUi.Header("Sorting Algorithm Comparison (by Name)");
        if (!HasDevices()) return;

        Console.WriteLine($"1) Real system data - {_manager.Count} device(s), 2000 runs each:");
        PrintBenchmark(SortBenchmark.Run(_manager.Devices, 2000));

        const int scaled = 1000;
        Console.WriteLine();
        Console.WriteLine($"2) Scaled in-memory data set - {scaled} generated devices (not saved), 5 runs each:");
        PrintBenchmark(SortBenchmark.Run(SortBenchmark.BuildScaledDataSet(scaled), 5));

        Console.WriteLine();
        Console.WriteLine("Bubble/Insertion are O(n^2); Merge and the built-in sort are O(n log n).");
        ConsoleUi.PauseForKey();
    }

    private static void PrintBenchmark(List<SortBenchmark.BenchmarkRow> rows)
    {
        foreach (var row in rows)
            Console.WriteLine($"   {row.Algorithm,-20}{row.AverageMicroseconds,12:0.0} microseconds");
    }

    private void SaveNow()
    {
        _manager.Save();
        ConsoleUi.Success("Data saved.");
    }

    private void Reload()
    {
        if (!ConsoleInput.Confirm("Reload from file? Unsaved changes will be lost"))
        {
            ConsoleUi.Warn("Reload cancelled.");
            return;
        }
        ConsoleUi.Info(_manager.Load());
    }

    private void ViewLog()
    {
        ConsoleUi.Header("Recent Activity Log (last 15 entries)");
        try
        {
            if (!File.Exists(_logFilePath))
            {
                ConsoleUi.Warn("The log file does not exist yet.");
            }
            else
            {
                foreach (var line in File.ReadLines(_logFilePath).TakeLast(15))
                    Console.WriteLine(line);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ConsoleUi.Error($"Could not read the log: {ex.Message}");
        }
        ConsoleUi.PauseForKey();
    }

    private bool ExitApplication()
    {
        try
        {
            _manager.Save();
            _logger.Info("Application closed by user.");
            ConsoleUi.Success("Data saved. Goodbye!");
            return true;
        }
        catch (DataFileException ex)
        {
            ConsoleUi.Error($"Could not save data: {ex.Message}");
            return ConsoleInput.Confirm("Exit anyway and lose unsaved changes?");
        }
    }

    // ------------------------------------------------------------------ helpers

    private bool HasDevices()
    {
        if (_manager.Count > 0) return true;
        ConsoleUi.Warn("There are no devices yet - add one first.");
        return false;
    }

    private string AskExistingId() =>
        ConsoleInput.ReadValidated("Device ID: ", text =>
            DeviceValidator.ValidateId(text) ??
            (_manager.IdExists(text) ? null : $"no device with ID '{text.ToUpperInvariant()}'."));

    private static string? NotBlank(string text) =>
        string.IsNullOrWhiteSpace(text) ? "please enter some text." : null;

    private static void ShowResults(IReadOnlyList<Device> results)
    {
        Console.WriteLine();
        if (results.Count == 0) ConsoleUi.Warn("No matching devices found.");
        else ConsoleUi.PrintDevices(results);
        ConsoleUi.PauseForKey();
    }
}