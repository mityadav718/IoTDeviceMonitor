using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Services;

/// <summary>Builds the health summary once and hands it to every registered exporter (TXT, CSV, ...).</summary>
public sealed class ReportService
{
    private readonly IEnumerable<IReportExporter> _exporters;
    private readonly IAppLogger _logger;
    private readonly string _directory;

    public ReportService(IEnumerable<IReportExporter> exporters, string directory, IAppLogger logger)
    {
        _exporters = exporters ?? throw new ArgumentNullException(nameof(exporters));
        _directory = directory ?? throw new ArgumentNullException(nameof(directory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>Exports the health report in every format and returns the created file paths.</summary>
    public IReadOnlyList<string> ExportAll(IReadOnlyList<Device> devices)
    {
        var summary = HealthSummary.Calculate(devices);
        var generatedAt = DateTime.Now;
        var paths = new List<string>();

        foreach (var exporter in _exporters)
        {
            var path = exporter.Export(summary, devices, _directory, generatedAt);
            paths.Add(path);
            _logger.Info($"{exporter.FormatName} health report exported: {path}");
        }
        return paths;
    }
}