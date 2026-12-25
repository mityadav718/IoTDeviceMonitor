using IoTDeviceMonitor.Data;
using IoTDeviceMonitor.Exceptions;
using IoTDeviceMonitor.Infrastructure;
using IoTDeviceMonitor.Reports;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.UI;

namespace IoTDeviceMonitor;

/// <summary>
/// Composition root: creates the objects and wires their dependencies together,
/// which keeps Program.cs to a single line.
/// </summary>
public static class Application
{
    public static int Run()
    {
        var logger = FileLogger.Instance;
        logger.Info("Application started.");

        try
        {
            var repository = new JsonDeviceRepository(AppPaths.DevicesFile, logger);
            var manager = new DeviceManager(repository, logger);

            // Observer: the auditor listens for status changes raised by the manager.
            _ = new StatusChangeAuditor(manager, logger);

            var reports = new ReportService(
                new Interfaces.IReportExporter[] { new TextReportExporter(), new CsvReportExporter() },
                AppPaths.ReportsDirectory, logger);

            try
            {
                Console.WriteLine(manager.Load());
            }
            catch (DataFileException ex)
            {
                ConsoleUi.Error($"Could not load data: {ex.Message}");
                ConsoleUi.Warn("Starting with an empty device list.");
            }

            new ConsoleMenu(manager, reports, logger, AppPaths.LogFile).Run();
            return 0;
        }
        catch (Exception ex)
        {
            // Last line of defence: log and exit with an error code instead of an unhandled crash.
            logger.Error("Fatal error.", ex);
            Console.Error.WriteLine($"A fatal error occurred: {ex.Message}");
            return 1;
        }
    }
}