using IoTDeviceMonitor.Data;
using IoTDeviceMonitor.Infrastructure;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Reports;
using IoTDeviceMonitor.Services;

var logger = FileLogger.Instance;
var manager = new DeviceManager(new JsonDeviceRepository(AppPaths.DevicesFile, logger), logger);
manager.Load();

var summary = HealthSummary.Calculate(manager.Devices);
Console.WriteLine($"Overall: {summary.Overall}  Online {summary.Online}/{summary.Total} ({summary.OnlinePercentage}%)");

var service = new ReportService(
    new IReportExporter[] { new TextReportExporter(), new CsvReportExporter() },
    AppPaths.ReportsDirectory, logger);
foreach (var path in service.ExportAll(manager.Devices)) Console.WriteLine("Wrote " + path);

Console.WriteLine();
Console.WriteLine("--- Benchmark: 1000 generated devices, 5 runs ---");
foreach (var row in SortBenchmark.Run(SortBenchmark.BuildScaledDataSet(1000), 5))
    Console.WriteLine($"{row.Algorithm,-20}{row.AverageMicroseconds,12:0.0} microseconds");