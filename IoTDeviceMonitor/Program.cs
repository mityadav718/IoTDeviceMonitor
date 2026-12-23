using IoTDeviceMonitor.Algorithms;
using IoTDeviceMonitor.Data;
using IoTDeviceMonitor.Infrastructure;
using IoTDeviceMonitor.Strategies;

var devices = new JsonDeviceRepository(AppPaths.DevicesFile, new NullLogger()).Load().Devices;

Console.WriteLine("--- Sorted by NAME (Bubble sort) ---");
foreach (var d in SortStrategies.ByName(SortAlgorithmType.Bubble).Sort(devices)) Console.WriteLine("  " + d);

Console.WriteLine("--- Sorted by IP (Merge sort) - note 192.168.1.9 comes before 192.168.1.10 ---");
foreach (var d in SortStrategies.ByIpAddress(SortAlgorithmType.Merge).Sort(devices)) Console.WriteLine("  " + d.IpAddress);

Console.WriteLine("--- Search by ID ---");
var sortedById = SortAlgorithms.MergeSort(devices, DeviceComparers.ById);
var binary = SearchAlgorithms.BinarySearchById(sortedById, "cam-202");
var linear = SearchAlgorithms.LinearSearchById(devices, "cam-202");
Console.WriteLine($"Binary: found={binary.Found} in {binary.Comparisons} comparisons");
Console.WriteLine($"Linear: found={linear.Found} in {linear.Comparisons} comparisons");

Console.WriteLine("--- Linear search: name contains 'camera' ---");
foreach (var d in SearchAlgorithms.LinearSearch(devices, x => x.Name.Contains("camera", StringComparison.OrdinalIgnoreCase)))
    Console.WriteLine("  " + d.Name);