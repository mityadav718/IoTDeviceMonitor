using IoTDeviceMonitor.Algorithms;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Strategies;
using IoTDeviceMonitor.Tests.Helpers;

namespace IoTDeviceMonitor.Tests;

public class AlgorithmTests
{
    private static List<Device> SampleDevices() => new()
    {
        Make.Sensor(id: "SEN-3", name: "Charlie", ip: "192.168.1.10"),
        Make.Camera(id: "CAM-1", name: "alpha",   ip: "192.168.1.9"),
        Make.Gateway(id: "GW-2",  name: "Bravo",   ip: "192.168.1.200"),
        Make.Sensor(id: "SEN-1", name: "Delta",   ip: "10.0.0.5", status: DeviceStatus.Offline),
        Make.Camera(id: "CAM-9", name: "Echo",    ip: "192.168.1.100", status: DeviceStatus.Maintenance),
    };

    [Theory]
    [InlineData(SortAlgorithmType.Bubble)]
    [InlineData(SortAlgorithmType.Insertion)]
    [InlineData(SortAlgorithmType.Merge)]
    [InlineData(SortAlgorithmType.BuiltIn)]
    public void EveryAlgorithm_SortsDevicesByName_IgnoringCase(SortAlgorithmType algorithm)
    {
        var sorted = algorithm.Run(SampleDevices(), DeviceComparers.ByName);

        Assert.Equal(new[] { "alpha", "Bravo", "Charlie", "Delta", "Echo" }, sorted.Select(d => d.Name));
    }

    [Theory]
    [InlineData(SortAlgorithmType.Bubble)]
    [InlineData(SortAlgorithmType.Insertion)]
    [InlineData(SortAlgorithmType.Merge)]
    [InlineData(SortAlgorithmType.BuiltIn)]
    public void EveryAlgorithm_SortsByIpNumerically(SortAlgorithmType algorithm)
    {
        var sorted = SortStrategies.ByIpAddress(algorithm).Sort(SampleDevices());

        Assert.Equal(
            new[] { "10.0.0.5", "192.168.1.9", "192.168.1.10", "192.168.1.100", "192.168.1.200" },
            sorted.Select(d => d.IpAddress));
    }

    [Fact]
    public void AllAlgorithms_ProduceIdenticalResults()
    {
        var expected = SortAlgorithms.BuiltInSort(SampleDevices(), DeviceComparers.ByStatus).Select(d => d.Id).ToList();

        foreach (var algorithm in Enum.GetValues<SortAlgorithmType>())
        {
            var actual = algorithm.Run(SampleDevices(), DeviceComparers.ByStatus).Select(d => d.Id).ToList();
            Assert.Equal(expected, actual);
        }
    }

    [Fact]
    public void Sorting_DoesNotModifyTheSourceList()
    {
        var source = SampleDevices();
        var originalOrder = source.Select(d => d.Id).ToList();

        SortAlgorithms.MergeSort(source, DeviceComparers.ById);
        SortAlgorithms.BubbleSort(source, DeviceComparers.ById);

        Assert.Equal(originalOrder, source.Select(d => d.Id));
    }

    [Fact]
    public void Sorting_EmptyAndSingleItemLists_AreHandled()
    {
        Assert.Empty(SortAlgorithms.MergeSort(new List<int>(), (a, b) => a.CompareTo(b)));
        Assert.Equal(new[] { 7 }, SortAlgorithms.BubbleSort(new[] { 7 }, (a, b) => a.CompareTo(b)));
        Assert.Equal(new[] { 7 }, SortAlgorithms.InsertionSort(new[] { 7 }, (a, b) => a.CompareTo(b)));
    }

    [Fact]
    public void MergeSort_IsStable()
    {
        // Sort pairs by key only; equal keys must keep their original relative order.
        var items = new[] { (Key: 2, Tag: "a"), (Key: 1, Tag: "b"), (Key: 2, Tag: "c"), (Key: 1, Tag: "d") };

        var sorted = SortAlgorithms.MergeSort(items, (x, y) => x.Key.CompareTo(y.Key));

        Assert.Equal(new[] { "b", "d", "a", "c" }, sorted.Select(i => i.Tag));
    }

    [Fact]
    public void MergeSort_HandlesLargeReversedInput()
    {
        var data = Enumerable.Range(1, 2000).Reverse().ToList();
        var sorted = SortAlgorithms.MergeSort(data, (a, b) => a.CompareTo(b));
        Assert.Equal(Enumerable.Range(1, 2000), sorted);
    }

    [Fact]
    public void BinarySearch_FindsEveryDevice_AndReportsComparisons()
    {
        var sorted = SortAlgorithms.MergeSort(SampleDevices(), DeviceComparers.ById);

        foreach (var device in sorted)
        {
            var outcome = SearchAlgorithms.BinarySearchById(sorted, device.Id);
            Assert.True(outcome.Found);
            Assert.Same(device, outcome.Item);
            Assert.InRange(outcome.Comparisons, 1, 3);   // log2(5) -> at most 3 probes
        }
    }

    [Fact]
    public void BinarySearch_MissingIdAndEmptyList_ReturnNotFound()
    {
        var sorted = SortAlgorithms.MergeSort(SampleDevices(), DeviceComparers.ById);

        Assert.False(SearchAlgorithms.BinarySearchById(sorted, "ZZZ-0").Found);
        Assert.False(SearchAlgorithms.BinarySearchById(new List<Device>(), "SEN-1").Found);
    }

    [Fact]
    public void LinearSearch_ReturnsAllMatches()
    {
        var offlineOrMaintenance = SearchAlgorithms.LinearSearch(SampleDevices(), d => d.Status != DeviceStatus.Online);
        Assert.Equal(2, offlineOrMaintenance.Count);
    }

    [Fact]
    public void LinearSearchById_CountsComparisonsUntilFound()
    {
        var devices = SampleDevices();
        var outcome = SearchAlgorithms.LinearSearchById(devices, "gw-2");   // third in the list

        Assert.True(outcome.Found);
        Assert.Equal(3, outcome.Comparisons);
    }
}