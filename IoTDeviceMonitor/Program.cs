using IoTDeviceMonitor.Infrastructure;

var log = FileLogger.Instance;          // Singleton: always the same object
log.Info("Application started.");
log.Warning("This is a warning.");
log.Error("This is an error.", new InvalidOperationException("demo problem"));

Console.WriteLine("Log file: " + AppPaths.LogFile);
Console.WriteLine();
Console.WriteLine(File.ReadAllText(AppPaths.LogFile));