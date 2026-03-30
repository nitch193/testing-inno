using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

namespace SimpleWinUI
{
    public static class UpdateManager
    {
        // Configured for local testing setup
        private const string UpdateJsonUrl = "http://localhost:8000/update.json";
        
        public static async Task<bool> CheckForUpdatesAsync(Action<string> statusCallback)
        {
            try
            {
                using var client = new HttpClient();
                statusCallback("Checking for updates...");
                var jsonResponse = await client.GetStringAsync(UpdateJsonUrl);

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var updateInfo = JsonSerializer.Deserialize<UpdateInfo>(jsonResponse, options);
                if (updateInfo == null) return false;

                // Assuming your app version is set the AssemblyVersion
                Version currentVersion = Assembly.GetExecutingAssembly().GetName().Version ?? new Version("1.0.0.0");
                Version serverVersion = new Version(updateInfo.LatestVersion);

                if (serverVersion > currentVersion)
                {
                    statusCallback($"Downloading update {updateInfo.LatestVersion}...");
                    await DownloadAndInstallUpdateAsync(updateInfo.DownloadUrl, statusCallback);
                    return true;
                }
            }
            catch (HttpRequestException)
            {
                statusCallback("Update check complete: Server unreachable.");
            }
            catch (Exception ex)
            {
                statusCallback($"Update check failed: {ex.Message}");
            }

            return false;
        }

        private static async Task DownloadAndInstallUpdateAsync(string installerUrl, Action<string> statusCallback)
        {
            try
            {
                string tempInstallerPath = Path.Combine(Path.GetTempPath(), "SimpleWinUI_Update.exe");
                
                using var client = new HttpClient();
                var installerBytes = await client.GetByteArrayAsync(installerUrl);
                await File.WriteAllBytesAsync(tempInstallerPath, installerBytes);

                statusCallback("Installing update...");

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = tempInstallerPath,
                    // /VERYSILENT absolutely silent, /SUPPRESSMSGBOXES no prompts, /NOCANCEL cannot abort
                    Arguments = "/VERYSILENT /SUPPRESSMSGBOXES /NOCANCEL",
                    UseShellExecute = true
                };
                Process.Start(startInfo);

                // Exit the app immediately so Inno Setup can overwrite our files without crashing!
                Environment.Exit(0); 
            }
            catch (Exception ex)
            {
                statusCallback($"Failed to download or run update: {ex.Message}");
            }
        }
    }

    public class UpdateInfo
    {
        public string LatestVersion { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
    }
}
