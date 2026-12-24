using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Factories;

/// <summary>
/// Factory Method pattern: callers ask for a <see cref="DeviceType"/> and receive the right concrete subclass,
/// so the UI never needs to know about SensorDevice/GatewayDevice/CameraDevice constructors.
/// </summary>
public static class DeviceFactory
{
    public static Device Create(DeviceType type, string id, string name, string ipAddress,
                                DeviceStatus status, string? detail = null)
    {
        var now = DateTime.Now;
        var info = string.IsNullOrWhiteSpace(detail) ? DefaultDetail(type) : detail.Trim();

        return type switch
        {
            DeviceType.Sensor => new SensorDevice(id, name, ipAddress, status, now, now, info),
            DeviceType.Gateway => new GatewayDevice(id, name, ipAddress, status, now, now, info),
            DeviceType.Camera => new CameraDevice(id, name, ipAddress, status, now, now, info),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported device type.")
        };
    }

    /// <summary>The type-specific attribute shown when prompting the user.</summary>
    public static string DetailLabel(DeviceType type) => type switch
    {
        DeviceType.Sensor => "Measurement type (e.g. Temperature)",
        DeviceType.Gateway => "Protocol (e.g. MQTT)",
        DeviceType.Camera => "Resolution (e.g. 1080p)",
        _ => "Detail"
    };

    public static string DefaultDetail(DeviceType type) => type switch
    {
        DeviceType.Sensor => "General",
        DeviceType.Gateway => "MQTT",
        DeviceType.Camera => "1080p",
        _ => "N/A"
    };
}