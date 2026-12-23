using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Data;

/// <summary>Outcome of loading the data file: the devices plus any problems that were tolerated.</summary>
public sealed record LoadResult(IReadOnlyList<Device> Devices, int SkippedRecords, string? Warning)
{
    public static LoadResult Empty(string? warning = null) => new(Array.Empty<Device>(), 0, warning);
}