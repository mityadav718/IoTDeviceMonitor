using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Algorithms;

/// <summary>Result of a search, including how many comparisons were needed (to compare algorithm efficiency).</summary>
public readonly record struct SearchOutcome<T>(T? Item, int Comparisons) where T : class
{
    public bool Found => Item is not null;
}

/// <summary>Manual search implementations run on real device data.</summary>
public static class SearchAlgorithms
{
    /// <summary>
    /// Linear search, O(n): returns EVERY element matching the predicate. Works on unsorted data.
    /// </summary>
    public static List<T> LinearSearch<T>(IEnumerable<T> source, Predicate<T> match)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(match);

        var results = new List<T>();
        foreach (var item in source)
            if (match(item)) results.Add(item);
        return results;
    }

    /// <summary>Linear search for the FIRST match by device ID, counting comparisons.</summary>
    public static SearchOutcome<Device> LinearSearchById(IReadOnlyList<Device> devices, string id)
    {
        ArgumentNullException.ThrowIfNull(devices);
        var key = (id ?? string.Empty).Trim().ToUpperInvariant();
        int comparisons = 0;
        foreach (var device in devices)
        {
            comparisons++;
            if (device.Id == key) return new SearchOutcome<Device>(device, comparisons);
        }
        return new SearchOutcome<Device>(null, comparisons);
    }

    /// <summary>
    /// Binary search, O(log n). PRECONDITION: <paramref name="sortedById"/> is sorted by ID (ordinal).
    /// </summary>
    public static SearchOutcome<Device> BinarySearchById(IReadOnlyList<Device> sortedById, string id)
    {
        ArgumentNullException.ThrowIfNull(sortedById);
        var key = (id ?? string.Empty).Trim().ToUpperInvariant();

        int low = 0, high = sortedById.Count - 1, comparisons = 0;
        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            comparisons++;
            int order = string.CompareOrdinal(sortedById[mid].Id, key);

            if (order == 0) return new SearchOutcome<Device>(sortedById[mid], comparisons);
            if (order < 0) low = mid + 1;
            else high = mid - 1;
        }
        return new SearchOutcome<Device>(null, comparisons);
    }
}