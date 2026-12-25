using System.Text;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;

namespace IoTDeviceMonitor.Reports;

/// <summary>Human-readable TXT health report.</summary>
public sealed class TextReportExporter : IReportExporter
{
    public string FormatName => "Text";
    public string FileExtension => ".txt";

    public string Export(HealthSummary summary, IReadOnlyList<Device> devices, string directory, DateTime generatedAt)
    {
        var sb = new StringBuilder();
        sb.AppendLine("==============================================");
        sb.AppendLine("        IoT DEVICE MONITOR - HEALTH REPORT");
        sb.AppendLine("==============================================");
        sb.AppendLine($"Generated : {generatedAt:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"Overall   : {summary.Overall.ToString().ToUpperInvariant()}");
        sb.AppendLine();
        sb.AppendLine("SUMMARY");
        sb.AppendLine($"  Total devices : {summary.Total}");
        sb.AppendLine($"  Online        : {summary.Online} ({summary.OnlinePercentage:0.#}%)");
        sb.AppendLine($"  Offline       : {summary.Offline}");
        sb.AppendLine($"  Maintenance   : {summary.Maintenance}");
        sb.AppendLine();
        sb.AppendLine("DEVICES BY TYPE");
        foreach (var pair in summary.CountByType.OrderBy(p => p.Key))
            sb.AppendLine($"  {pair.Key,-8}: {pair.Value}");
        sb.AppendLine();

        sb.AppendLine("CRITICAL DEVICES OFFLINE");
        if (summary.CriticalDevicesOffline.Count == 0) sb.AppendLine("  None");
        foreach (var d in summary.CriticalDevicesOffline)
            sb.AppendLine($"  ! {d.Id} - {d.Name} ({d.IpAddress})");
        sb.AppendLine();

        sb.AppendLine("DEVICES IN MAINTENANCE");
        if (summary.InMaintenance.Count == 0) sb.AppendLine("  None");
        foreach (var d in summary.InMaintenance)
            sb.AppendLine($"  - {d.Id} - {d.Name} ({d.IpAddress})");
        sb.AppendLine();

        sb.AppendLine("FULL DEVICE LIST");
        sb.AppendLine($"  {"ID",-10}{"Type",-9}{"Name",-26}{"IP Address",-16}{"Status",-12}");
        foreach (var d in devices)
            sb.AppendLine($"  {d.Id,-10}{d.Type,-9}{Truncate(d.Name, 24),-26}{d.IpAddress,-16}{d.Status,-12}");

        return ReportFile.Write(directory, "health_report", generatedAt, FileExtension, sb.ToString());
    }

    private static string Truncate(string text, int max) => text.Length <= max ? text : text[..(max - 1)] + "~";
}