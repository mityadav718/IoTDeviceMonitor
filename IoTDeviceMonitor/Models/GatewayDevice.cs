namespace IoTDeviceMonitor.Models;

public sealed class GatewayDevice : Device
{
    public GatewayDevice(string id, string name, string ipAddress, DeviceStatus status,
                 DateTime registeredAt, DateTime lastUpdated, string protocol)
        : base(id, name, ipAddress, status, registeredAt, lastUpdated)
    {
        Protocol = protocol;
    }

    public string Protocol { get; }
    public override DeviceType Type => DeviceType.Gateway;
    public override string Details => $"Protocol: {Protocol}";
    public override bool IsCritical => true;   // gateways are critical
}
