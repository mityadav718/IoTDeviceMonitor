namespace IoTDeviceMonitor.Algorithms;

/// <summary>Which sorting implementation a strategy should use.</summary>
public enum SortAlgorithmType
{
    Bubble,
    Insertion,
    Merge,
    BuiltIn
}

public static class SortAlgorithmTypeExtensions
{
    public static string DisplayName(this SortAlgorithmType type) => type switch
    {
        SortAlgorithmType.Bubble => "Bubble Sort",
        SortAlgorithmType.Insertion => "Insertion Sort",
        SortAlgorithmType.Merge => "Merge Sort",
        SortAlgorithmType.BuiltIn => "Built-in List.Sort",
        _ => type.ToString()
    };

    public static List<T> Run<T>(this SortAlgorithmType type, IEnumerable<T> source, Comparison<T> compare) => type switch
    {
        SortAlgorithmType.Bubble => SortAlgorithms.BubbleSort(source, compare),
        SortAlgorithmType.Insertion => SortAlgorithms.InsertionSort(source, compare),
        SortAlgorithmType.Merge => SortAlgorithms.MergeSort(source, compare),
        SortAlgorithmType.BuiltIn => SortAlgorithms.BuiltInSort(source, compare),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown sort algorithm.")
    };
}