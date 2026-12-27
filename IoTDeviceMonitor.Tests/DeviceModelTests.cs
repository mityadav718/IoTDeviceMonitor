using IoTDeviceMonitor.Exceptions;
using IoTDeviceMonitor.Factories;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Tests.Helpers;

namespace IoTDeviceMonitor.Tests;

public class DeviceModelTests
{
    [Theory]
    [InlineData(DeviceType.Sensor, typeof(SensorDevice))]
    [InlineData(DeviceType.Gateway, typeof(GatewayDevice))]
    [InlineData(DeviceType.Camera, typeof(CameraDevice))]
    public void Factory_CreatesCorrectConcreteType(DeviceType type, Type expected)
    {
        var device = DeviceFactory.Create(type, "X-1", "Test Device", "10.1.1.1", DeviceStatus.Online);
        Assert.IsType(expected, device);
        Assert.Equal(type, device.Type);
    }

    [Fact]
    public void Factory_UsesDefaultDetailWhenNoneSupplied()
    {
        var camera = (CameraDevice)DeviceFactory.Create(DeviceType.Camera, "C-1", "Cam", "10.1.1.2", DeviceStatus.Online);
        Assert.Equal("1080p", camera.Resolution);
    }

    [Fact]
    public void Polymorphism_OnlyGatewaysAreCritical()
    {
        Assert.True(Make.Gateway().IsCritical);
        Assert.False(Make.Sensor().IsCritical);
        Assert.False(Make.Camera().IsCritical);
    }

    [Fact]
    public void Constructor_NormalisesAndValidatesInput()
    {
        var device = Make.Sensor(id: " sen-7 ", name: "  Lab Sensor ", ip: "10.0.0.07");
        Assert.Equal("SEN-7", device.Id);
        Assert.Equal("Lab Sensor", device.Name);
        Assert.Equal("10.0.0.7", device.IpAddress);
    }

    [Fact]
    public void Constructor_InvalidIp_Throws() =>
        Assert.Throws<InvalidDeviceDataException>(() => Make.Sensor(ip: "300.1.1.1"));

    [Fact]
    public void SetStatus_ChangesStatusAndUpdatesTimestamp()
    {
        var device = Make.Sensor();
        var before = device.LastUpdated;
        Thread.Sleep(5);

        device.SetStatus(DeviceStatus.Maintenance);

        Assert.Equal(DeviceStatus.Maintenance, device.Status);
        Assert.True(device.LastUpdated > before);
    }

    [Fact]
    public void SetStatus_UndefinedEnumValue_Throws() =>
        Assert.Throws<InvalidDeviceDataException>(() => Make.Sensor().SetStatus((DeviceStatus)42));

    [Fact]
    public void CompareTo_OrdersByIdOrdinal()
    {
        Assert.True(Make.Sensor(id: "A-1", ip: "10.0.0.1").CompareTo(Make.Sensor(id: "B-1", ip: "10.0.0.2")) < 0);
        Assert.Equal(1, Make.Sensor().CompareTo(null));
    }
}