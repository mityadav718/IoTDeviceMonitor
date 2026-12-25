using System.Text;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;

namespace IoTDeviceMonitor.Reports;

/// <summary>CSV report (opens in Excel): one row per device, with a health flag.</summary>
public sealed class CsvReportExporter : IReportExporter
{
    public string FormatName => "CSV";
    public string FileExtension => ".csv";

    public string Export(HealthSummary summary, IReadOnlyList<Device> devices, string directory, DateTime generatedAt)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id,Type,Name,IpAddress,Status,Critical,Details,LastUpdated");
        foreach (var d in devices)
        {
            sb.AppendLine(string.Join(',',
                Escape(d.Id), Escape(d.Type.ToString()), Escape(d.Name), Escape(d.IpAddress),
                Escape(d.Status.ToString()), d.IsCritical ? "Yes" : "No", Escape(d.Details),
                Escape(d.LastUpdated.ToString("yyyy-MM-dd HH:mm:ss"))));
        }
        sb.AppendLine();
        sb.AppendLine($"Summary,Total={summary.Total},Online={summary.Online},Offline={summary.Offline}," +
                      $"Maintenance={summary.Maintenance},OnlinePercent={summary.OnlinePercentage:0.#},Overall={summary.Overall}");

        return ReportFile.Write(directory, "health_report", generatedAt, FileExtension, sb.ToString());
    }

    /// <summary>RFC 4180 style escaping: quote fields containing commas, quotes or line breaks.</summary>
    internal static string Escape(string value)
    {
        if (value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) < 0) return value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}