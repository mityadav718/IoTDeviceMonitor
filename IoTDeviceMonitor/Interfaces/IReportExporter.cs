using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;

namespace IoTDeviceMonitor.Interfaces;

/// <summary>Writes a system-health report in one particular format (TXT, CSV, ...).</summary>
public interface IReportExporter
{
    string FormatName { get; }
    string FileExtension { get; }

    /// <summary>Writes the report into <paramref name="directory"/> and returns the full file path.</summary>
    string Export(HealthSummary summary, IReadOnlyList<Device> devices, string directory, DateTime generatedAt);
}