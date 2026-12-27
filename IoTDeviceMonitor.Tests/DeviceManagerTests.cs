using IoTDeviceMonitor.Exceptions;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.Tests.Helpers;

namespace IoTDeviceMonitor.Tests;

public class DeviceManagerTests
{
    private readonly InMemoryRepository _repo = new();
    private readonly ListLogger _logger = new();
    private readonly DeviceManager _manager;

    public DeviceManagerTests() => _manager = new DeviceManager(_repo, _logger);

    [Fact]
    public void AddDevice_ValidDevice_IsStoredPersistedAndLogged()
    {
        _manager.AddDevice(Make.Sensor());

        Assert.Equal(1, _manager.Count);
        Assert.Equal(1, _repo.SaveCount);
        Assert.Contains(_logger.Messages, m => m.Contains("Device added: SEN-1"));
    }

    [Fact]
    public void AddDevice_DuplicateId_ThrowsAndDoesNotAdd()
    {
        _manager.AddDevice(Make.Sensor(id: "DEV-1", ip: "10.0.0.1"));

        Assert.Throws<DuplicateDeviceException>(() =>
            _manager.AddDevice(Make.Camera(id: "dev-1", ip: "10.0.0.9")));   // same ID, different case
        Assert.Equal(1, _manager.Count);
    }

    [Fact]
    public void AddDevice_DuplicateIpAddress_Throws()
    {
        _manager.AddDevice(Make.Sensor(id: "DEV-1", ip: "10.0.0.1"));

        var ex = Assert.Throws<DuplicateDeviceException>(() =>
            _manager.AddDevice(Make.Camera(id: "DEV-2", ip: "10.0.0.01")));  // same IP once normalised
        Assert.Contains("10.0.0.1", ex.Message);
    }

    [Fact]
    public void UpdateStatus_ChangesStatus_RaisesEvent_AndPersists()
    {
        _manager.AddDevice(Make.Gateway(id: "GW-1"));
        StatusChangedEventArgs? raised = null;
        _manager.StatusChanged += (_, e) => raised = e;

        bool changed = _manager.UpdateStatus("gw-1", DeviceStatus.Offline);

        Assert.True(changed);
        Assert.NotNull(raised);
        Assert.Equal(DeviceStatus.Online, raised!.OldStatus);
        Assert.Equal(DeviceStatus.Offline, raised.NewStatus);
        Assert.Equal(DeviceStatus.Offline, _repo.Stored.Single().Status);
    }

    [Fact]
    public void UpdateStatus_SameStatus_ReturnsFalseAndRaisesNoEvent()
    {
        _manager.AddDevice(Make.Sensor());
        bool raised = false;
        _manager.StatusChanged += (_, _) => raised = true;

        Assert.False(_manager.UpdateStatus("SEN-1", DeviceStatus.Online));
        Assert.False(raised);
    }

    [Fact]
    public void UpdateStatus_UnknownId_ThrowsDeviceNotFound() =>
        Assert.Throws<DeviceNotFoundException>(() => _manager.UpdateStatus("NOPE", DeviceStatus.Offline));

    [Fact]
    public void Auditor_LogsStatusChange_AndWarnsWhenCriticalDeviceGoesOffline()
    {
        _ = new StatusChangeAuditor(_manager, _logger);
        _manager.AddDevice(Make.Gateway(id: "GW-9"));

        _manager.UpdateStatus("GW-9", DeviceStatus.Offline);

        Assert.Contains(_logger.Messages, m => m.StartsWith("INFO Status changed: GW-9"));
        Assert.Contains(_logger.Messages, m => m.StartsWith("WARN CRITICAL device offline: GW-9"));
    }

    [Fact]
    public void UpdateDetails_DuplicateIp_ThrowsAndLeavesDeviceUnchanged()
    {
        _manager.AddDevice(Make.Sensor(id: "A-1", ip: "10.0.0.1"));
        _manager.AddDevice(Make.Sensor(id: "B-1", ip: "10.0.0.2"));

        Assert.Throws<DuplicateDeviceException>(() => _manager.UpdateDetails("B-1", "New Name", "10.0.0.1"));

        var b = _manager.GetById("B-1");
        Assert.Equal("10.0.0.2", b.IpAddress);
        Assert.Equal("Temp Sensor", b.Name);
    }

    [Fact]
    public void UpdateDetails_RenamesDevice()
    {
        _manager.AddDevice(Make.Sensor());
        _manager.UpdateDetails("SEN-1", "Boiler Room Sensor", null);
        Assert.Equal("Boiler Room Sensor", _manager.GetById("SEN-1").Name);
    }

    [Fact]
    public void RemoveDevice_RemovesIt_AndUnknownIdThrows()
    {
        _manager.AddDevice(Make.Sensor());
        _manager.RemoveDevice("SEN-1");

        Assert.Equal(0, _manager.Count);
        Assert.Throws<DeviceNotFoundException>(() => _manager.RemoveDevice("SEN-1"));
    }

    [Fact]
    public void Load_DiscardsDuplicatesFromRepository()
    {
        _repo.Stored.Add(Make.Sensor(id: "A-1", ip: "10.0.0.1"));
        _repo.Stored.Add(Make.Sensor(id: "A-1", ip: "10.0.0.2"));   // duplicate ID
        _repo.Stored.Add(Make.Sensor(id: "C-1", ip: "10.0.0.1"));   // duplicate IP

        var message = _manager.Load();

        Assert.Equal(1, _manager.Count);
        Assert.Contains("2 invalid/duplicate", message);
    }

    [Fact]
    public void FindByIdBinary_FindsDeviceRegardlessOfInsertionOrder()
    {
        var ids = new[] { "Z-9", "B-2", "M-5", "A-1", "Q-7" };   // deliberately unsorted
        for (int i = 0; i < ids.Length; i++)
            _manager.AddDevice(Make.Sensor(id: ids[i], ip: $"10.0.1.{i + 1}"));

        var outcome = _manager.FindByIdBinary("m-5");

        Assert.True(outcome.Found);
        Assert.Equal("M-5", outcome.Item!.Id);
        Assert.False(_manager.FindByIdBinary("NOPE").Found);
    }

    [Fact]
    public void SearchByName_IsCaseInsensitiveAndPartial()
    {
        _manager.AddDevice(Make.Sensor(id: "S-1", name: "Server Room Temp", ip: "10.0.0.1"));
        _manager.AddDevice(Make.Camera(id: "C-1", name: "Front Door", ip: "10.0.0.2"));

        var results = _manager.SearchByName("ROOM");

        Assert.Equal("S-1", results.Single().Id);
    }

    [Fact]
    public void FilterByStatus_ReturnsOnlyMatchingDevices()
    {
        _manager.AddDevice(Make.Sensor(id: "S-1", ip: "10.0.0.1", status: DeviceStatus.Offline));
        _manager.AddDevice(Make.Sensor(id: "S-2", ip: "10.0.0.2", status: DeviceStatus.Online));

        Assert.Equal("S-1", _manager.FilterByStatus(DeviceStatus.Offline).Single().Id);
    }
}