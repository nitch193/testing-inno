using System.Diagnostics;
using System.IO;

namespace SimpleWinUIService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Navigate to parent directory assuming service is in {app}\Service and UI is in {app}
        string? serviceDirectory = Path.GetDirectoryName(AppContext.BaseDirectory);
        string appPath = string.Empty;

        if (serviceDirectory != null)
        {
            appPath = Path.GetFullPath(Path.Combine(serviceDirectory, "..", "SimpleWinUI.exe"));
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            }

            if (!string.IsNullOrEmpty(appPath) && File.Exists(appPath))
            {
                Process? targetProcess = null;

                var processes = Process.GetProcessesByName("SimpleWinUI");
                if (processes.Length > 0)
                {
                    targetProcess = processes[0];
                    _logger.LogInformation("Attached to existing SimpleWinUI process (PID: {pid}).", targetProcess.Id);
                }
                else
                {
                    _logger.LogWarning("SimpleWinUI is not running. Starting from Service...");
                    try
                    {
                        bool success = ProcessExtensions.StartProcessAsCurrentUser(appPath, out int pid);
                        if (success)
                        {
                            _logger.LogInformation("Successfully started SimpleWinUI (PID: {pid}).", pid);
                            try
                            {
                                targetProcess = Process.GetProcessById(pid);
                            }
                            catch (ArgumentException)
                            {
                                _logger.LogWarning("Process exited immediately after starting.");
                            }
                        }
                        else
                        {
                            _logger.LogError("Failed to start SimpleWinUI using CreateProcessAsUser.");
                            await Task.Delay(5000, stoppingToken); // Delay before retry to avoid tight loop on failure
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error occurred attempting to start process.");
                        await Task.Delay(5000, stoppingToken); // Delay before retry 
                    }
                }

                if (targetProcess != null)
                {
                    try
                    {
                        targetProcess.EnableRaisingEvents = true; // Required for WaitForExitAsync
                        _logger.LogInformation("Awaiting exit of SimpleWinUI (PID: {pid})...", targetProcess.Id);
                        
                        await targetProcess.WaitForExitAsync(stoppingToken);
                        
                        _logger.LogWarning("SimpleWinUI process has exited. Watchdog will restart it.");
                        
                        // Wait a short moment before immediately restarting (prevents rapid crash-loop spam)
                        await Task.Delay(1000, stoppingToken); 
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        _logger.LogError(ex, "Error while waiting for process to exit.");
                        await Task.Delay(5000, stoppingToken);
                    }
                    finally
                    {
                        targetProcess.Dispose();
                    }
                }
            }
            else
            {
                _logger.LogWarning("Cannot find SimpleWinUI.exe at path: {path}", appPath);
                await Task.Delay(5000, stoppingToken); // Polling delay if file is completely missing
            }
        }
    }
}
