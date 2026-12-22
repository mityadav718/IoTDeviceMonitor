using System.Text.Json.Serialization;
using IoTDeviceMonitor.Validation;

namespace IoTDeviceMonitor.Models;

public sealed class GatewayDevice : Device
{
    [JsonConstructor]
    public GatewayDevice(string id, string name, string ipAddress, DeviceStatus status,
                         DateTime registeredAt, DateTime lastUpdated, string protocol)
        : base(id, name, ipAddress, status, registeredAt, lastUpdated)
    {
        Protocol = DeviceValidator.NormalizeDetail(protocol, "Protocol");
    }

    public string Protocol { get; }

    public override DeviceType Type => DeviceType.Gateway;
    public override string Details => $"Protocol: {Protocol}";

    /// <summary>Gateways carry traffic for many other devices, so they are critical.</summary>
    public override bool IsCritical => true;
}