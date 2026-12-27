using IoTDeviceMonitor.Data;
using IoTDeviceMonitor.Exceptions;
using IoTDeviceMonitor.Infrastructure;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Tests.Helpers;

namespace IoTDeviceMonitor.Tests;

public class PersistenceTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "iot-tests-" + Guid.NewGuid().ToString("N"));
    private readonly ListLogger _logger = new();
    private string FilePath => Path.Combine(_dir, "devices.json");

    public PersistenceTests() => Directory.CreateDirectory(_dir);

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    [Fact]
    public void SaveThenLoad_RoundTripsEveryDeviceTypeAndField()
    {
        var repo = new JsonDeviceRepository(FilePath, _logger);
        var devices = new List<Device>
        {
            Make.Sensor(id: "S-1", ip: "10.0.0.1"),
            Make.Gateway(id: "G-1", ip: "10.0.0.2", status: DeviceStatus.Offline),
            Make.Camera(id: "C-1", ip: "10.0.0.3", status: DeviceStatus.Maintenance)
        };

        repo.Save(devices);
        var loaded = repo.Load();

        Assert.Equal(3, loaded.Devices.Count);
        Assert.Equal(0, loaded.SkippedRecords);
        Assert.IsType<SensorDevice>(loaded.Devices[0]);
        Assert.IsType<GatewayDevice>(loaded.Devices[1]);
        Assert.IsType<CameraDevice>(loaded.Devices[2]);
        Assert.Equal(DeviceStatus.Offline, loaded.Devices[1].Status);
        Assert.Equal("MQTT", ((GatewayDevice)loaded.Devices[1]).Protocol);
        Assert.Equal(devices[2].LastUpdated, loaded.Devices[2].LastUpdated);
    }

    [Fact]
    public void Load_MissingFile_ReturnsEmptyWithWarning()
    {
        var result = new JsonDeviceRepository(FilePath, _logger).Load();

        Assert.Empty(result.Devices);
        Assert.NotNull(result.Warning);
    }

    [Fact]
    public void Load_MalformedJson_ReturnsEmpty_AndKeepsABackupOfTheBadFile()
    {
        File.WriteAllText(FilePath, "{ definitely not json ");

        var result = new JsonDeviceRepository(FilePath, _logger).Load();

        Assert.Empty(result.Devices);
        Assert.Contains("backup", result.Warning!, StringComparison.OrdinalIgnoreCase);
        Assert.Single(Directory.GetFiles(_dir, "*.bak"));
    }

    [Fact]
    public void Load_SkipsMalformedRecords_ButKeepsGoodOnes()
    {
        File.WriteAllText(FilePath, """
        [
          {"kind":"sensor","id":"S-1","name":"Good Sensor","ipAddress":"10.0.0.1","status":"Online","registeredAt":"2026-01-01T00:00:00","lastUpdated":"2026-01-01T00:00:00","measurementType":"Temp"},
          {"kind":"sensor","id":"S-2","name":"Bad IP","ipAddress":"999.9.9.9","status":"Online","registeredAt":"2026-01-01T00:00:00","lastUpdated":"2026-01-01T00:00:00","measurementType":"Temp"},
          {"kind":"unknown-type","id":"X-1"}
        ]
        """);

        var result = new JsonDeviceRepository(FilePath, _logger).Load();

        Assert.Equal("S-1", result.Devices.Single().Id);
        Assert.Equal(2, result.SkippedRecords);
    }

    [Fact]
    public void Load_EmptyFile_ReturnsEmptyList()
    {
        File.WriteAllText(FilePath, "   ");
        Assert.Empty(new JsonDeviceRepository(FilePath, _logger).Load().Devices);
    }

    [Fact]
    public void Save_ToInvalidLocation_ThrowsDataFileException()
    {
        // A path whose "directory" is actually an existing file cannot be created.
        var blocker = Path.Combine(_dir, "blocker");
        File.WriteAllText(blocker, "x");
        var repo = new JsonDeviceRepository(Path.Combine(blocker, "devices.json"), _logger);

        Assert.Throws<DataFileException>(() => repo.Save(new[] { Make.Sensor() }));
    }

    [Fact]
    public void FileLogger_AppendsTimestampedLevelledLines()
    {
        var logPath = Path.Combine(_dir, "logs", "activity.log");
        var logger = new FileLogger(logPath);

        logger.Info("hello");
        logger.Warning("careful");
        logger.Error("boom", new InvalidOperationException("bad"));

        var lines = File.ReadAllLines(logPath);
        Assert.Equal(3, lines.Length);
        Assert.Contains("[INFO ] hello", lines[0]);
        Assert.Contains("[WARN ] careful", lines[1]);
        Assert.Contains("[ERROR] boom | InvalidOperationException: bad", lines[2]);
    }
}