namespace IoTDeviceMonitor.Algorithms;

/// <summary>
/// Manual (hand-written) sorting algorithms plus a wrapper around the built-in sort for comparison.
/// Every method returns a NEW list and leaves the source untouched.
/// </summary>
public static class SortAlgorithms
{
    /// <summary>Bubble sort - O(n^2) worst case, O(n) when already sorted (early exit). Stable.</summary>
    public static List<T> BubbleSort<T>(IEnumerable<T> source, Comparison<T> compare)
    {
        var items = Prepare(source, compare);
        for (int pass = 0; pass < items.Count - 1; pass++)
        {
            bool swapped = false;
            for (int i = 0; i < items.Count - 1 - pass; i++)
            {
                if (compare(items[i], items[i + 1]) > 0)
                {
                    (items[i], items[i + 1]) = (items[i + 1], items[i]);
                    swapped = true;
                }
            }
            if (!swapped) break; // already sorted
        }
        return items;
    }

    /// <summary>Insertion sort - O(n^2) worst case, very fast on small/nearly-sorted data. Stable.</summary>
    public static List<T> InsertionSort<T>(IEnumerable<T> source, Comparison<T> compare)
    {
        var items = Prepare(source, compare);
        for (int i = 1; i < items.Count; i++)
        {
            var current = items[i];
            int j = i - 1;
            while (j >= 0 && compare(items[j], current) > 0)
            {
                items[j + 1] = items[j];
                j--;
            }
            items[j + 1] = current;
        }
        return items;
    }

    /// <summary>Merge sort - O(n log n) in all cases. Stable (equal items keep their original order).</summary>
    public static List<T> MergeSort<T>(IEnumerable<T> source, Comparison<T> compare)
    {
        var items = Prepare(source, compare).ToArray();
        if (items.Length < 2) return items.ToList();

        var buffer = new T[items.Length];
        MergeSortRange(items, buffer, 0, items.Length - 1, compare);
        return items.ToList();
    }

    /// <summary>The framework's built-in List&lt;T&gt;.Sort (introsort), used as the benchmark baseline.</summary>
    public static List<T> BuiltInSort<T>(IEnumerable<T> source, Comparison<T> compare)
    {
        var items = Prepare(source, compare);
        items.Sort(compare);
        return items;
    }

    private static List<T> Prepare<T>(IEnumerable<T> source, Comparison<T> compare)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(compare);
        return source.ToList(); // defensive copy
    }

    private static void MergeSortRange<T>(T[] items, T[] buffer, int low, int high, Comparison<T> compare)
    {
        if (low >= high) return;

        int mid = low + (high - low) / 2;
        MergeSortRange(items, buffer, low, mid, compare);
        MergeSortRange(items, buffer, mid + 1, high, compare);

        int left = low, right = mid + 1, k = low;
        while (left <= mid && right <= high)
        {
            // Take from the right only if strictly smaller -> keeps the sort stable.
            buffer[k++] = compare(items[right], items[left]) < 0 ? items[right++] : items[left++];
        }
        while (left <= mid) buffer[k++] = items[left++];
        while (right <= high) buffer[k++] = items[right++];

        Array.Copy(buffer, low, items, low, high - low + 1);
    }
}