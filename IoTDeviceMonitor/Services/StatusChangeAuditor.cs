using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Services;

/// <summary>
/// Observer: subscribes to <see cref="DeviceManager.StatusChanged"/> and writes audit entries.
/// The manager knows nothing about auditing - more observers (e-mail alerts, etc.) could be added without changing it.
/// </summary>
public sealed class StatusChangeAuditor
{
    private readonly IAppLogger _logger;

    public StatusChangeAuditor(DeviceManager manager, IAppLogger logger)
    {
        ArgumentNullException.ThrowIfNull(manager);
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        manager.StatusChanged += OnStatusChanged;
    }

    private void OnStatusChanged(object? sender, StatusChangedEventArgs e)
    {
        _logger.Info($"Status changed: {e.Device.Id} '{e.Device.Name}' {e.OldStatus} -> {e.NewStatus}");

        if (e.Device.IsCritical && e.NewStatus == DeviceStatus.Offline)
            _logger.Warning($"CRITICAL device offline: {e.Device.Id} '{e.Device.Name}' ({e.Device.IpAddress})");
    }
}