using IoTDeviceMonitor.Models;

var now = DateTime.Now;
Device gw = new GatewayDevice("gw-1", "Main Gateway", "192.168.1.1", DeviceStatus.Online, now, now, "MQTT");
Device sensor = new SensorDevice("sen-1", "Temp Sensor", "192.168.1.10", DeviceStatus.Online, now, now, "Temperature");

foreach (Device d in new[] { gw, sensor })
    Console.WriteLine($"{d}  | critical? {d.IsCritical} | {d.Details}");