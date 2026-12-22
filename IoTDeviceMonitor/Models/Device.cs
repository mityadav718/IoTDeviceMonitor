namespace IoTDeviceMonitor.Models;

/// <summary>STEP 2 (simple version): abstract parent of all devices. Step 3 replaces it with a validated version.</summary>
public abstract class Device : IComparable<Device>
{
    protected Device(string id, string name, string ipAddress, DeviceStatus status,
                     DateTime registeredAt, DateTime lastUpdated)
    {
        Id = id.Trim().ToUpperInvariant();
        Name = name.Trim();
        IpAddress = ipAddress.Trim();
        Status = status;
        RegisteredAt = registeredAt;
        LastUpdated = lastUpdated;
    }

    public string Id { get; }                       // cannot change after creation
    public string Name { get; private set; }        // private set = encapsulation
    public string IpAddress { get; private set; }
    public DeviceStatus Status { get; private set; }
    public DateTime RegisteredAt { get; }
    public DateTime LastUpdated { get; private set; }

    public abstract DeviceType Type { get; }        // every child must provide this
    public abstract string Details { get; }
    public virtual bool IsCritical => false;        // children may override this (polymorphism)

    public void SetStatus(DeviceStatus newStatus) { Status = newStatus; LastUpdated = DateTime.Now; }
    public void Rename(string newName) { Name = newName.Trim(); LastUpdated = DateTime.Now; }
    public void ChangeIpAddress(string newIp) { IpAddress = newIp.Trim(); LastUpdated = DateTime.Now; }

    public int CompareTo(Device? other) => other is null ? 1 : string.CompareOrdinal(Id, other.Id);
    public override string ToString() => $"{Id} | {Type} | {Name} | {IpAddress} | {Status}";
}
