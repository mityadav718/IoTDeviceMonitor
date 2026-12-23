using IoTDeviceMonitor.Algorithms;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Strategies;

/// <summary>
/// Strategy pattern: pairs a field comparison (WHAT to sort by) with an algorithm (HOW to sort).
/// The manager only depends on <see cref="ISortStrategy"/>, so new orderings need no changes to it.
/// </summary>
public sealed class ComparisonSortStrategy : ISortStrategy
{
    private readonly Comparison<Device> _comparison;
    private readonly SortAlgorithmType _algorithm;

    public ComparisonSortStrategy(string fieldName, Comparison<Device> comparison, SortAlgorithmType algorithm)
    {
        _comparison = comparison ?? throw new ArgumentNullException(nameof(comparison));
        _algorithm = algorithm;
        Name = $"{fieldName} ({algorithm.DisplayName()})";
    }

    public string Name { get; }

    public List<Device> Sort(IEnumerable<Device> devices) => _algorithm.Run(devices, _comparison);
}