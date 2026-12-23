using IoTDeviceMonitor.Interfaces;

namespace IoTDeviceMonitor.Infrastructure;

/// <summary>Null Object: a logger that does nothing. Used where logging is not wanted (e.g. benchmarks).</summary>
public sealed class NullLogger : IAppLogger
{
    public void Info(string message) { }
    public void Warning(string message) { }
    public void Error(string message, Exception? exception = null) { }
}