using IoTDeviceMonitor.Data;
using IoTDeviceMonitor.Factories;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Tests.Helpers;

/// <summary>In-memory repository so DeviceManager tests never touch the disk.</summary>
public sealed class InMemoryRepository : IDeviceRepository
{
    public List<Device> Stored { get; } = new();
    public int SaveCount { get; private set; }
    public string Location => "memory";

    public LoadResult Load() => new(Stored.ToList(), 0, null);

    public void Save(IEnumerable<Device> devices)
    {
        Stored.Clear();
        Stored.AddRange(devices);
        SaveCount++;
    }
}

/// <summary>Logger that records messages so tests can assert on the audit trail.</summary>
public sealed class ListLogger : IAppLogger
{
    public List<string> Messages { get; } = new();
    public void Info(string message) => Messages.Add("INFO " + message);
    public void Warning(string message) => Messages.Add("WARN " + message);
    public void Error(string message, Exception? exception = null) => Messages.Add("ERROR " + message);
}

public static class Make
{
    public static Device Sensor(string id = "SEN-1", string name = "Temp Sensor", string ip = "10.0.0.1",
                                DeviceStatus status = DeviceStatus.Online) =>
        DeviceFactory.Create(DeviceType.Sensor, id, name, ip, status, "Temperature");

    public static Device Gateway(string id = "GW-1", string name = "Main Gateway", string ip = "10.0.0.2",
                                 DeviceStatus status = DeviceStatus.Online) =>
        DeviceFactory.Create(DeviceType.Gateway, id, name, ip, status, "MQTT");

    public static Device Camera(string id = "CAM-1", string name = "Door Camera", string ip = "10.0.0.3",
                                DeviceStatus status = DeviceStatus.Online) =>
        DeviceFactory.Create(DeviceType.Camera, id, name, ip, status, "1080p");
}