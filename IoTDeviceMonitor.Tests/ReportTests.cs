using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Reports;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.Tests.Helpers;

namespace IoTDeviceMonitor.Tests;

public class ReportTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "iot-reports-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    [Fact]
    public void HealthSummary_CountsStatusesAndPercentage()
    {
        var summary = HealthSummary.Calculate(new[]
        {
            Make.Sensor(id: "S-1", ip: "10.0.0.1", status: DeviceStatus.Online),
            Make.Sensor(id: "S-2", ip: "10.0.0.2", status: DeviceStatus.Online),
            Make.Sensor(id: "S-3", ip: "10.0.0.3", status: DeviceStatus.Online),
            Make.Camera(id: "C-1", ip: "10.0.0.4", status: DeviceStatus.Offline),
            Make.Camera(id: "C-2", ip: "10.0.0.5", status: DeviceStatus.Maintenance)
        });

        Assert.Equal(5, summary.Total);
        Assert.Equal(3, summary.Online);
        Assert.Equal(1, summary.Offline);
        Assert.Equal(1, summary.Maintenance);
        Assert.Equal(60.0, summary.OnlinePercentage);
        Assert.Equal(OverallHealth.Degraded, summary.Overall);
    }

    [Fact]
    public void HealthSummary_CriticalGatewayOffline_ForcesCriticalEvenWhenMostDevicesAreOnline()
    {
        var devices = new List<Device> { Make.Gateway(id: "GW-1", ip: "10.0.1.1", status: DeviceStatus.Offline) };
        for (int i = 1; i <= 9; i++)
            devices.Add(Make.Sensor(id: $"S-{i}", ip: $"10.0.2.{i}"));

        var summary = HealthSummary.Calculate(devices);

        Assert.Equal(90.0, summary.OnlinePercentage);
        Assert.Equal(OverallHealth.Critical, summary.Overall);
        Assert.Equal("GW-1", summary.CriticalDevicesOffline.Single().Id);
    }

    [Fact]
    public void HealthSummary_NoDevices_IsNoData() =>
        Assert.Equal(OverallHealth.NoData, HealthSummary.Calculate(Array.Empty<Device>()).Overall);

    [Fact]
    public void ReportService_WritesTxtAndCsvFilesWithExpectedContent()
    {
        var devices = new List<Device>
        {
            Make.Sensor(id: "S-1", name: "Lab, Room \"A\"", ip: "10.0.0.1"),
            Make.Gateway(id: "GW-1", ip: "10.0.0.2", status: DeviceStatus.Offline)
        };
        var service = new ReportService(
            new IoTDeviceMonitor.Interfaces.IReportExporter[] { new TextReportExporter(), new CsvReportExporter() },
            _dir, new ListLogger());

        var paths = service.ExportAll(devices);

        Assert.Equal(2, paths.Count);
        Assert.All(paths, p => Assert.True(File.Exists(p)));

        var txt = File.ReadAllText(paths.Single(p => p.EndsWith(".txt")));
        Assert.Contains("HEALTH REPORT", txt);
        Assert.Contains("CRITICAL", txt);
        Assert.Contains("GW-1", txt);

        var csv = File.ReadAllText(paths.Single(p => p.EndsWith(".csv")));
        Assert.Contains("Id,Type,Name,IpAddress,Status,Critical,Details,LastUpdated", csv);
        Assert.Contains("\"Lab, Room \"\"A\"\"\"", csv);   // comma and quotes correctly escaped
    }
}