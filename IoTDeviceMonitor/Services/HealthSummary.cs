using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Services;

public enum OverallHealth
{
    NoData,
    Healthy,
    Degraded,
    Critical
}

/// <summary>
/// Immutable snapshot of system health, calculated from the device list.
/// Rules: any critical device (gateway) offline => Critical; otherwise >= 80% online => Healthy,
/// >= 50% => Degraded, below that => Critical.
/// </summary>
public sealed class HealthSummary
{
    private HealthSummary() { }

    public int Total { get; private init; }
    public int Online { get; private init; }
    public int Offline { get; private init; }
    public int Maintenance { get; private init; }
    public double OnlinePercentage { get; private init; }
    public OverallHealth Overall { get; private init; }
    public IReadOnlyList<Device> CriticalDevicesOffline { get; private init; } = Array.Empty<Device>();
    public IReadOnlyList<Device> InMaintenance { get; private init; } = Array.Empty<Device>();
    public IReadOnlyDictionary<DeviceType, int> CountByType { get; private init; } = new Dictionary<DeviceType, int>();

    public static HealthSummary Calculate(IEnumerable<Device> devices)
    {
        ArgumentNullException.ThrowIfNull(devices);
        var list = devices.ToList();

        int online = list.Count(d => d.Status == DeviceStatus.Online);
        int offline = list.Count(d => d.Status == DeviceStatus.Offline);
        int maintenance = list.Count(d => d.Status == DeviceStatus.Maintenance);
        double percentage = list.Count == 0 ? 0 : Math.Round(online * 100.0 / list.Count, 1);

        var criticalDown = list.Where(d => d.IsCritical && d.Status == DeviceStatus.Offline).ToList();

        OverallHealth overall;
        if (list.Count == 0) overall = OverallHealth.NoData;
        else if (criticalDown.Count > 0) overall = OverallHealth.Critical;
        else if (percentage >= 80) overall = OverallHealth.Healthy;
        else if (percentage >= 50) overall = OverallHealth.Degraded;
        else overall = OverallHealth.Critical;

        var byType = new Dictionary<DeviceType, int>();
        foreach (var device in list)
            byType[device.Type] = byType.GetValueOrDefault(device.Type) + 1;

        return new HealthSummary
        {
            Total = list.Count,
            Online = online,
            Offline = offline,
            Maintenance = maintenance,
            OnlinePercentage = percentage,
            Overall = overall,
            CriticalDevicesOffline = criticalDown,
            InMaintenance = list.Where(d => d.Status == DeviceStatus.Maintenance).ToList(),
            CountByType = byType
        };
    }
}