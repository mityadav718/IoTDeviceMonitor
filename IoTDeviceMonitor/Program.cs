using IoTDeviceMonitor.Exceptions;
using IoTDeviceMonitor.Models;

var now = DateTime.Now;

// 1) good data is accepted and cleaned up
var ok = new SensorDevice(" sen-7 ", "  Lab Sensor ", "10.0.0.07", DeviceStatus.Online, now, now, "Humidity");
Console.WriteLine($"Accepted: {ok}");

// 2) bad data is rejected
string[] badIps = { "999.1.1.1", "192.168.1", "abc", "0.0.0.0" };
foreach (var ip in badIps)
{
    try
    {
        _ = new SensorDevice("S-1", "Test", ip, DeviceStatus.Online, now, now, "Temp");
        Console.WriteLine($"ERROR - {ip} was accepted!");
    }
    catch (InvalidDeviceDataException ex)
    {
        Console.WriteLine($"Rejected '{ip}': {ex.Message}");
    }
}