using System.Diagnostics;
using IoTDeviceMonitor.Algorithms;
using IoTDeviceMonitor.Factories;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Strategies;

namespace IoTDeviceMonitor.Services;

/// <summary>Times each sorting algorithm so manual implementations can be compared with the built-in sort.</summary>
public static class SortBenchmark
{
    public sealed record BenchmarkRow(string Algorithm, double AverageMicroseconds);

    /// <summary>Average time (microseconds) per sort of <paramref name="devices"/> by name.</summary>
    public static List<BenchmarkRow> Run(IReadOnlyList<Device> devices, int iterations)
    {
        if (iterations < 1) throw new ArgumentOutOfRangeException(nameof(iterations));

        var rows = new List<BenchmarkRow>();
        foreach (SortAlgorithmType algorithm in Enum.GetValues<SortAlgorithmType>())
        {
            algorithm.Run(devices, DeviceComparers.ByName); // warm-up (JIT)

            long start = Stopwatch.GetTimestamp();
            for (int i = 0; i < iterations; i++)
                algorithm.Run(devices, DeviceComparers.ByName);
            var elapsed = Stopwatch.GetElapsedTime(start);

            rows.Add(new BenchmarkRow(algorithm.DisplayName(), elapsed.TotalMicroseconds / iterations));
        }
        return rows;
    }

    /// <summary>
    /// Builds an in-memory, shuffled data set of <paramref name="count"/> devices (never saved) so the
    /// O(n^2) versus O(n log n) difference becomes visible.
    /// </summary>
    public static List<Device> BuildScaledDataSet(int count)
    {
        var random = new Random(42); // fixed seed -> repeatable results
        var list = new List<Device>(count);
        for (int i = 0; i < count; i++)
        {
            var ip = $"10.{(i / 65025) % 256}.{(i / 255) % 255 + 1}.{i % 255 + 1}";
            list.Add(DeviceFactory.Create(DeviceType.Sensor, $"BENCH-{i:D5}", $"Sensor {random.Next(100000):D5}",
                ip, DeviceStatus.Online));
        }
        return list;
    }
}