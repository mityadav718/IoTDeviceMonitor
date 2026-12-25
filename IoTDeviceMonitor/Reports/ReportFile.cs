using IoTDeviceMonitor.Exceptions;

namespace IoTDeviceMonitor.Reports;

/// <summary>Shared helper that writes report text to a time-stamped file with I/O error handling.</summary>
internal static class ReportFile
{
    public static string Write(string directory, string baseName, DateTime timestamp, string extension, string content)
    {
        try
        {
            Directory.CreateDirectory(directory);
            var path = Path.Combine(directory, $"{baseName}_{timestamp:yyyyMMdd_HHmmss}{extension}");
            File.WriteAllText(path, content);
            return path;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataFileException($"Could not write report to '{directory}': {ex.Message}", ex);
        }
    }
}