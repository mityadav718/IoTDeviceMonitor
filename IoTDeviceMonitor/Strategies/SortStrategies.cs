using IoTDeviceMonitor.Algorithms;
using IoTDeviceMonitor.Interfaces;

namespace IoTDeviceMonitor.Strategies;

/// <summary>Ready-made strategies for each sortable field.</summary>
public static class SortStrategies
{
    public static IReadOnlyList<(string Field, Comparison<Models.Device> Comparison)> Fields { get; } = new[]
    {
        ("ID", (Comparison<Models.Device>)DeviceComparers.ById),
        ("Name", DeviceComparers.ByName),
        ("IP Address", DeviceComparers.ByIpAddress),
        ("Status", DeviceComparers.ByStatus),
        ("Last Updated", DeviceComparers.ByLastUpdatedNewestFirst)
    };

    public static ISortStrategy Create(int fieldIndex, SortAlgorithmType algorithm)
    {
        if (fieldIndex < 0 || fieldIndex >= Fields.Count)
            throw new ArgumentOutOfRangeException(nameof(fieldIndex));
        var (field, comparison) = Fields[fieldIndex];
        return new ComparisonSortStrategy(field, comparison, algorithm);
    }

    public static ISortStrategy ById(SortAlgorithmType algorithm = SortAlgorithmType.Merge) => Create(0, algorithm);
    public static ISortStrategy ByName(SortAlgorithmType algorithm = SortAlgorithmType.Merge) => Create(1, algorithm);
    public static ISortStrategy ByIpAddress(SortAlgorithmType algorithm = SortAlgorithmType.Merge) => Create(2, algorithm);
    public static ISortStrategy ByStatus(SortAlgorithmType algorithm = SortAlgorithmType.Merge) => Create(3, algorithm);
    public static ISortStrategy ByLastUpdated(SortAlgorithmType algorithm = SortAlgorithmType.Merge) => Create(4, algorithm);
}