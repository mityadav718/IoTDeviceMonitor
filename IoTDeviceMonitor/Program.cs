using IoTDeviceMonitor.Data;
using IoTDeviceMonitor.Infrastructure;

var repo = new JsonDeviceRepository(AppPaths.DevicesFile, FileLogger.Instance);

// LOAD the sample data copied next to the exe
var result = repo.Load();
Console.WriteLine($"Loaded {result.Devices.Count} devices. Warning: {result.Warning ?? "none"}");
foreach (var d in result.Devices) Console.WriteLine("  " + d);

// SAVE a copy and LOAD it back to prove the round trip keeps the correct subclasses
var copy = new JsonDeviceRepository(Path.Combine(AppPaths.DataDirectory, "roundtrip-test.json"), FileLogger.Instance);
copy.Save(result.Devices);
var again = copy.Load();
Console.WriteLine($"Round trip: {again.Devices.Count} devices, first is a {again.Devices[0].GetType().Name}");

// Robustness: a missing file does not crash
var missing = new JsonDeviceRepository(Path.Combine(AppPaths.DataDirectory, "nope.json"), FileLogger.Instance).Load();
Console.WriteLine("Missing file -> " + missing.Warning);