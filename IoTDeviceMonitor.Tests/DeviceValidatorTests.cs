using IoTDeviceMonitor.Exceptions;
using IoTDeviceMonitor.Validation;

namespace IoTDeviceMonitor.Tests;

public class DeviceValidatorTests
{
    [Theory]
    [InlineData("192.168.1.10")]
    [InlineData("10.0.0.1")]
    [InlineData("255.255.255.254")]
    [InlineData(" 172.16.0.5 ")]
    public void ValidateIpAddress_AcceptsValidIpv4(string ip) =>
        Assert.Null(DeviceValidator.ValidateIpAddress(ip));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("256.1.1.1")]
    [InlineData("192.168.1")]
    [InlineData("192.168.1.1.1")]
    [InlineData("abc.def.ghi.jkl")]
    [InlineData("192.168.-1.1")]
    [InlineData("0.0.0.0")]
    [InlineData("255.255.255.255")]
    public void ValidateIpAddress_RejectsInvalidIpv4(string ip) =>
        Assert.NotNull(DeviceValidator.ValidateIpAddress(ip));

    [Theory]
    [InlineData("DEV-001")]
    [InlineData("sen_2")]
    [InlineData("AB")]
    public void ValidateId_AcceptsValidIds(string id) =>
        Assert.Null(DeviceValidator.ValidateId(id));

    [Theory]
    [InlineData("")]
    [InlineData("A")]
    [InlineData("has space")]
    [InlineData("bad!id")]
    [InlineData("THIS-ID-IS-WAY-TOO-LONG-123")]
    public void ValidateId_RejectsInvalidIds(string id) =>
        Assert.NotNull(DeviceValidator.ValidateId(id));

    [Fact]
    public void NormalizeId_TrimsAndUpperCases() =>
        Assert.Equal("DEV-9", DeviceValidator.NormalizeId("  dev-9 "));

    [Fact]
    public void NormalizeIpAddress_RemovesLeadingZeros() =>
        Assert.Equal("192.168.1.5", DeviceValidator.NormalizeIpAddress("192.168.001.005"));

    [Fact]
    public void NormalizeName_InvalidName_ThrowsInvalidDeviceDataException() =>
        Assert.Throws<InvalidDeviceDataException>(() => DeviceValidator.NormalizeName(" "));

    [Fact]
    public void IpToUInt_OrdersNumericallyNotAlphabetically()
    {
        // As strings "192.168.1.10" < "192.168.1.9", but numerically 9 < 10.
        Assert.True(DeviceValidator.IpToUInt("192.168.1.9") < DeviceValidator.IpToUInt("192.168.1.10"));
    }
}