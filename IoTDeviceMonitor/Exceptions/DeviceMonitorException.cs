namespace IoTDeviceMonitor.Exceptions;

/// <summary>Base type for all expected, application-level errors.</summary>
public class DeviceMonitorException : Exception
{
    public DeviceMonitorException(string message) : base(message) { }
    public DeviceMonitorException(string message, Exception inner) : base(message, inner) { }
}

public sealed class DuplicateDeviceException : DeviceMonitorException
{
    public DuplicateDeviceException(string message) : base(message) { }
}

public sealed class DeviceNotFoundException : DeviceMonitorException
{
    public DeviceNotFoundException(string id) : base($"No device with ID '{id}' was found.") { }
}

public sealed class InvalidDeviceDataException : DeviceMonitorException
{
    public InvalidDeviceDataException(string message) : base(message) { }
}

public sealed class DataFileException : DeviceMonitorException
{
    public DataFileException(string message, Exception inner) : base(message, inner) { }
}

public sealed class EndOfInputException : Exception
{
    public EndOfInputException() : base("End of input reached.") { }
}