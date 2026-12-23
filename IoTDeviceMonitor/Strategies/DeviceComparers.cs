using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Strategies;

/// <summary>
/// Comparison functions for every sortable field. Each falls back to ID as a tie-breaker so the
/// ordering is total and every sort algorithm (stable or not) produces the identical result.
/// </summary>
public static class DeviceComparers
{
    public static int ById(Device a, Device b) => string.CompareOrdinal(a.Id, b.Id);

    public static int ByName(Device a, Device b)
    {
        int result = string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
        return result != 0 ? result : ById(a, b);
    }

    /// <summary>Numeric IP order (192.168.1.9 comes before 192.168.1.10, unlike string order).</summary>
    public static int ByIpAddress(Device a, Device b)
    {
        int result = a.IpValue.CompareTo(b.IpValue);
        return result != 0 ? result : ById(a, b);
    }

    /// <summary>Online first, then Maintenance, then Offline.</summary>
    public static int ByStatus(Device a, Device b)
    {
        int result = StatusRank(a.Status).CompareTo(StatusRank(b.Status));
        return result != 0 ? result : ById(a, b);
    }

    /// <summary>Most recently updated first.</summary>
    public static int ByLastUpdatedNewestFirst(Device a, Device b)
    {
        int result = b.LastUpdated.CompareTo(a.LastUpdated);
        return result != 0 ? result : ById(a, b);
    }

    private static int StatusRank(DeviceStatus status) => status switch
    {
        DeviceStatus.Online => 0,
        DeviceStatus.Maintenance => 1,
        _ => 2
    };
}