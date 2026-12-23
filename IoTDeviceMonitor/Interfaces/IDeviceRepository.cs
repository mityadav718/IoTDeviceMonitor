using IoTDeviceMonitor.Data;
using IoTDeviceMonitor.Models;
using System.IO.Pipelines;

namespace IoTDeviceMonitor.Interfaces;

/// <summary>Repository abstraction: hides HOW devices are stored (JSON file, memory, database...).</summary>
public interface IDeviceRepository
{
    /// <summary>Human-readable storage location (used in messages).</summary>
    string Location { get; }

    /// <summary>Loads every stored device. Never throws for missing/malformed data - it reports a warning instead.</summary>
    LoadResult Load();

    /// <summary>Persists the complete device list.</summary>
    void Save(IEnumerable<Device> devices);
}