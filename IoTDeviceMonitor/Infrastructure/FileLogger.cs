using System.Diagnostics;
using IoTDeviceMonitor.Interfaces;

namespace IoTDeviceMonitor.Infrastructure;

/// <summary>
/// Singleton pattern: exactly one logger instance writes to the TXT audit log, guarded by a lock so
/// concurrent callers cannot interleave lines. A logging failure never crashes the application.
/// </summary>
public sealed class FileLogger : IAppLogger
{
    private static readonly Lazy<FileLogger> LazyInstance = new(() => new FileLogger(AppPaths.LogFile));

    /// <summary>The single shared logger.</summary>
    public static FileLogger Instance => LazyInstance.Value;

    private readonly object _sync = new();
    private readonly string _path;

    // Internal (not private) only so unit tests can point a logger at a temp file.
    internal FileLogger(string path) => _path = path;

    public string FilePath => _path;

    public void Info(string message) => Write("INFO ", message);
    public void Warning(string message) => Write("WARN ", message);

    public void Error(string message, Exception? exception = null) =>
        Write("ERROR", exception is null ? message : $"{message} | {exception.GetType().Name}: {exception.Message}");

    private void Write(string level, string message)
    {
        var singleLine = message.Replace("\r", " ").Replace("\n", " ");
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {singleLine}{Environment.NewLine}";
        try
        {
            lock (_sync)
            {
                var directory = Path.GetDirectoryName(_path);
                if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
                File.AppendAllText(_path, line);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Debug.WriteLine($"Logging failed: {ex.Message}");
        }
    }
}