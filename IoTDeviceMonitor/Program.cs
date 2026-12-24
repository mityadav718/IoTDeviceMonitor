using IoTDeviceMonitor.Factories;
using IoTDeviceMonitor.Models;

foreach (var type in Enum.GetValues<DeviceType>())
{
    var d = DeviceFactory.Create(type, $"{type}-1".ToUpper(), $"Demo {type}", $"10.0.0.{(int)type + 1}", DeviceStatus.Online);
    Console.WriteLine($"{type,-8} -> {d.GetType().Name,-14} {d.Details}   critical={d.IsCritical}");
}