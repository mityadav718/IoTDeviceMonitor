using System.Text.Json.Serialization;
using IoTDeviceMonitor.Validation;

namespace IoTDeviceMonitor.Models;

public sealed class CameraDevice : Device
{
    [JsonConstructor]
    public CameraDevice(string id, string name, string ipAddress, DeviceStatus status,
                        DateTime registeredAt, DateTime lastUpdated, string resolution)
        : base(id, name, ipAddress, status, registeredAt, lastUpdated)
    {
        Resolution = DeviceValidator.NormalizeDetail(resolution, "Resolution");
    }

    public string Resolution { get; }

    public override DeviceType Type => DeviceType.Camera;
    public override string Details => $"Resolution: {Resolution}";
}