using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Interfaces;

/// <summary>Strategy interface: each implementation encapsulates one way of ordering devices.</summary>
public interface ISortStrategy
{
    /// <summary>Display name, e.g. "Name (Merge Sort)".</summary>
    string Name { get; }

    /// <summary>Returns a NEW sorted list; the source list is never modified.</summary>
    List<Device> Sort(IEnumerable<Device> devices);
}