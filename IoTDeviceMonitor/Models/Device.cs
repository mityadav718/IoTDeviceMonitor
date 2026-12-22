using System.Text.Json.Serialization;
using IoTDeviceMonitor.Validation;

namespace IoTDeviceMonitor.Models;

/// <summary>
/// Abstract base class for every monitored IoT device (inheritance root).
/// State is encapsulated (private setters, validated mutators); subclasses supply
/// device-specific behaviour (polymorphism). The JSON attributes are used later for saving.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(SensorDevice), "sensor")]
[JsonDerivedType(typeof(GatewayDevice), "gateway")]
[JsonDerivedType(typeof(CameraDevice), "camera")]
public abstract class Device : IComparable<Device>
{
    private string _ipAddress = string.Empty;

    protected Device(string id, string name, string ipAddress, DeviceStatus status,
                     DateTime registeredAt, DateTime lastUpdated)
    {
        Id = DeviceValidator.NormalizeId(id);
        Name = DeviceValidator.NormalizeName(name);
        IpAddress = DeviceValidator.NormalizeIpAddress(ipAddress);
        Status = DeviceValidator.EnsureStatus(status);
        RegisteredAt = registeredAt;
        LastUpdated = lastUpdated;
    }

    public string Id { get; }
    public string Name { get; private set; }

    public string IpAddress
    {
        get => _ipAddress;
        private set
        {
            _ipAddress = value;
            IpValue = DeviceValidator.IpToUInt(value);
        }
    }

    public DeviceStatus Status { get; private set; }
    public DateTime RegisteredAt { get; }
    public DateTime LastUpdated { get; private set; }

    /// <summary>Numeric form of the IP address, used for correct numeric sorting.</summary>
    [JsonIgnore]
    public uint IpValue { get; private set; }

    [JsonIgnore]
    public abstract DeviceType Type { get; }

    [JsonIgnore]
    public abstract string Details { get; }

    [JsonIgnore]
    public virtual bool IsCritical => false;

    public void SetStatus(DeviceStatus newStatus)
    {
        Status = DeviceValidator.EnsureStatus(newStatus);
        LastUpdated = DateTime.Now;
    }

    public void Rename(string newName)
    {
        Name = DeviceValidator.NormalizeName(newName);
        LastUpdated = DateTime.Now;
    }

    public void ChangeIpAddress(string newIp)
    {
        IpAddress = DeviceValidator.NormalizeIpAddress(newIp);
        LastUpdated = DateTime.Now;
    }

    public int CompareTo(Device? other) =>
        other is null ? 1 : string.CompareOrdinal(Id, other.Id);

    public override string ToString() => $"{Id} | {Type} | {Name} | {IpAddress} | {Status}";
}