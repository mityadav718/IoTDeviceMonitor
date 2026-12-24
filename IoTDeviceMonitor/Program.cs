using IoTDeviceMonitor.Data;
using IoTDeviceMonitor.Exceptions;
using IoTDeviceMonitor.Infrastructure;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;

var logger = FileLogger.Instance;
var manager = new DeviceManager(new JsonDeviceRepository(AppPaths.DevicesFile, logger), logger);
_ = new StatusChangeAuditor(manager, logger);          // Observer listens for status changes

Console.WriteLine(manager.Load());

var now = DateTime.Now;
manager.AddDevice(new SensorDevice("SEN-900", "Test Sensor", "192.168.9.9", DeviceStatus.Online, now, now, "Pressure"));
Console.WriteLine("Added SEN-900. Count = " + manager.Count);

try   // duplicate ID must be rejected
{
    manager.AddDevice(new SensorDevice("sen-900", "Clone", "192.168.9.10", DeviceStatus.Online, now, now, "Pressure"));
}
catch (DuplicateDeviceException ex) { Console.WriteLine("Rejected duplicate ID: " + ex.Message); }

try   // duplicate IP must be rejected
{
    manager.AddDevice(new SensorDevice("SEN-901", "Clone", "192.168.9.9", DeviceStatus.Online, now, now, "Pressure"));
}
catch (DuplicateDeviceException ex) { Console.WriteLine("Rejected duplicate IP: " + ex.Message); }

manager.UpdateStatus("GW-001", DeviceStatus.Offline);   // critical device -> WARN in log
Console.WriteLine("GW-001 is now " + manager.GetById("GW-001").Status);

manager.RemoveDevice("SEN-900");
Console.WriteLine("Removed SEN-900. Count = " + manager.Count);
manager.UpdateStatus("GW-001", DeviceStatus.Online);    // put it back so later steps start from clean data

Console.WriteLine();
Console.WriteLine("--- activity.log ---");
Console.WriteLine(File.ReadAllText(AppPaths.LogFile));