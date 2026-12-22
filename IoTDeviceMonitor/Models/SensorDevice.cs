using System.Text.Json.Serialization;
using IoTDeviceMonitor.Validation;

namespace IoTDeviceMonitor.Models;

public sealed class SensorDevice : Device
{
    [JsonConstructor]
    public SensorDevice(string id, string name, string ipAddress, DeviceStatus status,
                        DateTime registeredAt, DateTime lastUpdated, string measurementType)
        : base(id, name, ipAddress, status, registeredAt, lastUpdated)
    {
        MeasurementType = DeviceValidator.NormalizeDetail(measurementType, "Measurement type");
    }

    public string MeasurementType { get; }

    public override DeviceType Type => DeviceType.Sensor;
    public override string Details => $"Measures: {MeasurementType}";
}