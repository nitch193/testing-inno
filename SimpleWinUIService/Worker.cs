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
                var processes = Process.GetProcessesByName("SimpleWinUI");
                if (processes.Length == 0)
                {
                    _logger.LogWarning("SimpleWinUI is not running. Starting from Service...");
                    try
                    {
                        bool success = ProcessExtensions.StartProcessAsCurrentUser(appPath);
                        if (success)
                        {
                            _logger.LogInformation("Successfully started SimpleWinUI.");
                        }
                        else
                        {
                            _logger.LogError("Failed to start SimpleWinUI using CreateProcessAsUser.");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error occurred attempting to start process.");
                    }
                }
            }
            else
            {
                _logger.LogWarning("Cannot find SimpleWinUI.exe at path: {path}", appPath);
            }

            await Task.Delay(5000, stoppingToken);
        }
    }
}
