using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Services;

/// <summary>Event data raised by <see cref="DeviceManager"/> whenever a device status changes (Observer pattern).</summary>
public sealed class StatusChangedEventArgs : EventArgs
{
    public StatusChangedEventArgs(Device device, DeviceStatus oldStatus, DeviceStatus newStatus)
    {
        Device = device;
        OldStatus = oldStatus;
        NewStatus = newStatus;
    }

    public Device Device { get; }
    public DeviceStatus OldStatus { get; }
    public DeviceStatus NewStatus { get; }
}