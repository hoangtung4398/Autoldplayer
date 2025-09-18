using System.Diagnostics;
using System.Runtime.InteropServices;

namespace AutoLDPlayer;

/// <summary>
/// Main class for controlling LDPlayer instances
/// </summary>
public class LDPlayerController
{
    private readonly string _ldPlayerPath;
    private readonly int _instanceIndex;
    private Process? _ldPlayerProcess;

    public LDPlayerController(string ldPlayerPath = @"C:\LDPlayer\LDPlayer4.0", int instanceIndex = 0)
    {
        _ldPlayerPath = ldPlayerPath;
        _instanceIndex = instanceIndex;
    }

    /// <summary>
    /// Start LDPlayer instance
    /// </summary>
    /// <returns>True if started successfully</returns>
    public async Task<bool> StartAsync()
    {
        try
        {
            string ldconsolePath = Path.Combine(_ldPlayerPath, "ldconsole.exe");
            
            if (!File.Exists(ldconsolePath))
            {
                Console.WriteLine($"LDConsole not found at: {ldconsolePath}");
                return false;
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = ldconsolePath,
                Arguments = $"launch --index {_instanceIndex}",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            _ldPlayerProcess = Process.Start(startInfo);
            
            if (_ldPlayerProcess != null)
            {
                Console.WriteLine($"Starting LDPlayer instance {_instanceIndex}...");
                await Task.Delay(5000); // Wait for startup
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error starting LDPlayer: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Stop LDPlayer instance
    /// </summary>
    /// <returns>True if stopped successfully</returns>
    public async Task<bool> StopAsync()
    {
        try
        {
            string ldconsolePath = Path.Combine(_ldPlayerPath, "ldconsole.exe");
            
            var startInfo = new ProcessStartInfo
            {
                FileName = ldconsolePath,
                Arguments = $"quit --index {_instanceIndex}",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process != null)
            {
                await process.WaitForExitAsync();
                Console.WriteLine($"Stopped LDPlayer instance {_instanceIndex}");
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error stopping LDPlayer: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Install APK file to the LDPlayer instance
    /// </summary>
    /// <param name="apkPath">Path to APK file</param>
    /// <returns>True if installed successfully</returns>
    public async Task<bool> InstallApkAsync(string apkPath)
    {
        try
        {
            if (!File.Exists(apkPath))
            {
                Console.WriteLine($"APK file not found: {apkPath}");
                return false;
            }

            string ldconsolePath = Path.Combine(_ldPlayerPath, "ldconsole.exe");
            
            var startInfo = new ProcessStartInfo
            {
                FileName = ldconsolePath,
                Arguments = $"installapp --index {_instanceIndex} --filename \"{apkPath}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process != null)
            {
                await process.WaitForExitAsync();
                var output = await process.StandardOutput.ReadToEndAsync();
                Console.WriteLine($"APK installation output: {output}");
                return process.ExitCode == 0;
            }

            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error installing APK: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Uninstall app from the LDPlayer instance
    /// </summary>
    /// <param name="packageName">Package name of the app to uninstall</param>
    /// <returns>True if uninstalled successfully</returns>
    public async Task<bool> UninstallAppAsync(string packageName)
    {
        try
        {
            string ldconsolePath = Path.Combine(_ldPlayerPath, "ldconsole.exe");
            
            var startInfo = new ProcessStartInfo
            {
                FileName = ldconsolePath,
                Arguments = $"uninstallapp --index {_instanceIndex} --packagename \"{packageName}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process != null)
            {
                await process.WaitForExitAsync();
                Console.WriteLine($"Uninstalled app: {packageName}");
                return process.ExitCode == 0;
            }

            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error uninstalling app: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Get list of all LDPlayer instances
    /// </summary>
    /// <returns>List of instance information</returns>
    public async Task<List<string>> GetInstanceListAsync()
    {
        try
        {
            string ldconsolePath = Path.Combine(_ldPlayerPath, "ldconsole.exe");
            
            var startInfo = new ProcessStartInfo
            {
                FileName = ldconsolePath,
                Arguments = "list2",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process != null)
            {
                await process.WaitForExitAsync();
                var output = await process.StandardOutput.ReadToEndAsync();
                return output.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();
            }

            return new List<string>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting instance list: {ex.Message}");
            return new List<string>();
        }
    }

    /// <summary>
    /// Execute ADB command on the LDPlayer instance
    /// </summary>
    /// <param name="command">ADB command to execute</param>
    /// <returns>Command output</returns>
    public async Task<string> ExecuteAdbCommandAsync(string command)
    {
        try
        {
            string ldconsolePath = Path.Combine(_ldPlayerPath, "ldconsole.exe");
            
            var startInfo = new ProcessStartInfo
            {
                FileName = ldconsolePath,
                Arguments = $"adb --index {_instanceIndex} --command \"{command}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process != null)
            {
                await process.WaitForExitAsync();
                var output = await process.StandardOutput.ReadToEndAsync();
                return output;
            }

            return string.Empty;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error executing ADB command: {ex.Message}");
            return string.Empty;
        }
    }

    /// <summary>
    /// Dispose resources
    /// </summary>
    public void Dispose()
    {
        _ldPlayerProcess?.Dispose();
    }
}