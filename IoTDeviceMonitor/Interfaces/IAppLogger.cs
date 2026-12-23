namespace IoTDeviceMonitor.Interfaces;

/// <summary>Abstraction over the audit log so other classes do not depend on a concrete file logger.</summary>
public interface IAppLogger
{
    void Info(string message);
    void Warning(string message);
    void Error(string message, Exception? exception = null);
}