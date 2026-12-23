using System.Text.Json;
using System.Text.Json.Serialization;
using IoTDeviceMonitor.Exceptions;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Data;

/// <summary>
/// Repository pattern implementation that persists devices as JSON.
/// Robust I/O: a missing file starts empty, a corrupt file is backed up (never silently lost),
/// and individually malformed records are skipped instead of aborting the whole load.
/// Saves are written to a temp file first and then moved into place so a crash cannot truncate the data.
/// </summary>
public sealed class JsonDeviceRepository : IDeviceRepository
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _filePath;
    private readonly IAppLogger _logger;

    public JsonDeviceRepository(string filePath, IAppLogger logger)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public string Location => _filePath;

    public LoadResult Load()
    {
        if (!File.Exists(_filePath))
        {
            const string msg = "Data file not found - starting with an empty device list.";
            _logger.Warning($"{msg} ({_filePath})");
            return LoadResult.Empty(msg);
        }

        string json;
        try
        {
            json = File.ReadAllText(_filePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error($"Could not read data file '{_filePath}'.", ex);
            throw new DataFileException($"Could not read '{_filePath}': {ex.Message}", ex);
        }

        if (string.IsNullOrWhiteSpace(json))
        {
            const string msg = "Data file is empty - starting with an empty device list.";
            _logger.Warning(msg);
            return LoadResult.Empty(msg);
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(json);
        }
        catch (JsonException ex)
        {
            return HandleCorruptFile($"Data file is not valid JSON ({ex.Message}).");
        }

        using (document)
        {
            if (document.RootElement.ValueKind != JsonValueKind.Array)
                return HandleCorruptFile("Data file does not contain a JSON array of devices.");

            var devices = new List<Device>();
            int skipped = 0;

            foreach (var element in document.RootElement.EnumerateArray())
            {
                try
                {
                    var device = element.Deserialize<Device>(Options);
                    if (device is null) skipped++;
                    else devices.Add(device);
                }
                catch (Exception ex)
                {
                    // Malformed single record (bad IP, unknown kind, missing field...) - skip it, keep the rest.
                    skipped++;
                    _logger.Warning($"Skipped malformed device record: {ex.Message}");
                }
            }

            var warning = skipped > 0 ? $"{skipped} malformed record(s) were skipped while loading." : null;
            return new LoadResult(devices, skipped, warning);
        }
    }

    public void Save(IEnumerable<Device> devices)
    {
        ArgumentNullException.ThrowIfNull(devices);
        var tempPath = _filePath + ".tmp";
        try
        {
            var directory = Path.GetDirectoryName(Path.GetFullPath(_filePath));
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            var json = JsonSerializer.Serialize(devices.ToList(), Options);
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, _filePath, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error($"Could not save data file '{_filePath}'.", ex);
            throw new DataFileException($"Could not save '{_filePath}': {ex.Message}", ex);
        }
    }

    /// <summary>Keeps a copy of an unreadable file so the user's data is never destroyed, then starts empty.</summary>
    private LoadResult HandleCorruptFile(string reason)
    {
        string? backup = null;
        try
        {
            backup = $"{_filePath}.corrupt-{DateTime.Now:yyyyMMdd-HHmmss}.bak";
            File.Copy(_filePath, backup, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            backup = null;
        }

        var message = backup is null
            ? $"{reason} Starting with an empty device list."
            : $"{reason} A backup was saved to '{Path.GetFileName(backup)}'. Starting with an empty device list.";
        _logger.Error(message);
        return LoadResult.Empty(message);
    }
}