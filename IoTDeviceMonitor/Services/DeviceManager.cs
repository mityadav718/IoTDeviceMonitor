using IoTDeviceMonitor.Algorithms;
using IoTDeviceMonitor.Exceptions;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Strategies;
using IoTDeviceMonitor.Validation;

namespace IoTDeviceMonitor.Services;

/// <summary>
/// Core business logic: owns the in-memory device collection and enforces the rules
/// (unique IDs and IPs, validation, persistence after every change, audit logging).
/// It depends only on abstractions (<see cref="IDeviceRepository"/>, <see cref="IAppLogger"/>).
/// </summary>
public class DeviceManager
{
    private readonly List<Device> _devices = new();
    private readonly IDeviceRepository _repository;
    private readonly IAppLogger _logger;

    public DeviceManager(IDeviceRepository repository, IAppLogger logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>Raised after a device status changes successfully (Observer pattern).</summary>
    public event EventHandler<StatusChangedEventArgs>? StatusChanged;

    public IReadOnlyList<Device> Devices => _devices;
    public int Count => _devices.Count;

    // ------------------------------------------------------------------ persistence

    /// <summary>Loads devices from the repository, discarding duplicates. Returns a message for the user.</summary>
    public string Load()
    {
        var result = _repository.Load();
        _devices.Clear();
        int duplicates = 0;

        foreach (var device in result.Devices)
        {
            if (IdExists(device.Id) || IpExists(device.IpAddress))
            {
                duplicates++;
                _logger.Warning($"Duplicate record ignored while loading: {device.Id} / {device.IpAddress}");
                continue;
            }
            _devices.Add(device);
        }

        var message = $"Loaded {_devices.Count} device(s) from '{_repository.Location}'.";
        int totalSkipped = result.SkippedRecords + duplicates;
        if (totalSkipped > 0) message += $" {totalSkipped} invalid/duplicate record(s) were skipped.";
        // Informational warnings (missing/corrupt file) are shown; skipped-record warnings are already counted above.
        if (result.Warning != null && result.SkippedRecords == 0) message += $" Note: {result.Warning}";

        _logger.Info(message);
        return message;
    }

    /// <summary>Writes the current devices to the repository.</summary>
    public void Save()
    {
        _repository.Save(_devices);
        _logger.Info($"Saved {_devices.Count} device(s) to '{_repository.Location}'.");
    }

    // ------------------------------------------------------------------ queries

    public bool IdExists(string id) =>
        SearchAlgorithms.LinearSearchById(_devices, id).Found;

    public bool IpExists(string ip)
    {
        var error = DeviceValidator.ValidateIpAddress(ip);
        if (error != null) return false;
        var canonical = DeviceValidator.NormalizeIpAddress(ip);
        return _devices.Any(d => d.IpAddress == canonical);
    }

    public Device GetById(string id)
    {
        var outcome = SearchAlgorithms.LinearSearchById(_devices, id);
        return outcome.Item ?? throw new DeviceNotFoundException(id.Trim().ToUpperInvariant());
    }

    // ------------------------------------------------------------------ commands

    /// <summary>Adds a device, rejecting duplicate IDs or IP addresses.</summary>
    public void AddDevice(Device device)
    {
        ArgumentNullException.ThrowIfNull(device);

        if (IdExists(device.Id))
            throw new DuplicateDeviceException($"A device with ID '{device.Id}' already exists.");
        if (_devices.Any(d => d.IpAddress == device.IpAddress))
            throw new DuplicateDeviceException($"IP address {device.IpAddress} is already assigned to another device.");

        _devices.Add(device);
        _logger.Info($"Device added: {device.Id} '{device.Name}' [{device.Type}] {device.IpAddress} ({device.Status})");
        Save();
    }

    /// <summary>Changes a device's status. Returns false (and does nothing) when the status is unchanged.</summary>
    public bool UpdateStatus(string id, DeviceStatus newStatus)
    {
        var device = GetById(id);
        var oldStatus = device.Status;
        if (oldStatus == newStatus) return false;

        device.SetStatus(newStatus);
        StatusChanged?.Invoke(this, new StatusChangedEventArgs(device, oldStatus, newStatus));
        Save();
        return true;
    }

    /// <summary>Updates the name and/or IP address. Pass null to leave a field unchanged.</summary>
    public void UpdateDetails(string id, string? newName, string? newIpAddress)
    {
        var device = GetById(id);

        string? canonicalIp = null;
        if (newIpAddress != null)
        {
            canonicalIp = DeviceValidator.NormalizeIpAddress(newIpAddress);
            if (_devices.Any(d => d.IpAddress == canonicalIp && d.Id != device.Id))
                throw new DuplicateDeviceException($"IP address {canonicalIp} is already assigned to another device.");
        }

        // Validate the name first so a bad name cannot leave the device half-updated.
        string? canonicalName = newName != null ? DeviceValidator.NormalizeName(newName) : null;

        if (canonicalName != null) device.Rename(canonicalName);
        if (canonicalIp != null) device.ChangeIpAddress(canonicalIp);

        _logger.Info($"Device updated: {device.Id} now '{device.Name}' / {device.IpAddress}");
        Save();
    }

    public void RemoveDevice(string id)
    {
        var device = GetById(id);
        _devices.Remove(device);
        _logger.Info($"Device removed: {device.Id} '{device.Name}'");
        Save();
    }

    // ------------------------------------------------------------------ search & sort

    /// <summary>Binary search by ID. The list is first sorted by ID (merge sort) because binary search requires it.</summary>
    public SearchOutcome<Device> FindByIdBinary(string id)
    {
        var sorted = SortAlgorithms.MergeSort(_devices, DeviceComparers.ById);
        return SearchAlgorithms.BinarySearchById(sorted, id);
    }

    public SearchOutcome<Device> FindByIdLinear(string id) =>
        SearchAlgorithms.LinearSearchById(_devices, id);

    /// <summary>Linear search: devices whose name contains the text (case-insensitive).</summary>
    public List<Device> SearchByName(string text)
    {
        var term = (text ?? string.Empty).Trim();
        return SearchAlgorithms.LinearSearch(_devices,
            d => d.Name.Contains(term, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Linear search: devices whose IP address contains the text (e.g. "192.168.1.").</summary>
    public List<Device> SearchByIpAddress(string text)
    {
        var term = (text ?? string.Empty).Trim();
        return SearchAlgorithms.LinearSearch(_devices, d => d.IpAddress.Contains(term, StringComparison.Ordinal));
    }

    public List<Device> FilterByStatus(DeviceStatus status) =>
        SearchAlgorithms.LinearSearch(_devices, d => d.Status == status);

    /// <summary>Sorts a copy of the devices using the supplied strategy.</summary>
    public List<Device> Sort(ISortStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        return strategy.Sort(_devices);
    }
}