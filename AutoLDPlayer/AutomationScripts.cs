namespace AutoLDPlayer;

/// <summary>
/// High-level automation scripts for common LDPlayer tasks
/// </summary>
public class AutomationScripts
{
    private readonly LDPlayerController _controller;
    private readonly DeviceInteraction _deviceInteraction;
    private readonly LDPlayerConfig _config;

    public AutomationScripts(LDPlayerController controller, LDPlayerConfig? config = null)
    {
        _controller = controller;
        _deviceInteraction = new DeviceInteraction(controller);
        _config = config ?? LDPlayerConfig.Default;
    }

    /// <summary>
    /// Complete setup: Start LDPlayer, wait for device, take initial screenshot
    /// </summary>
    /// <returns>True if setup completed successfully</returns>
    public async Task<bool> CompleteSetupAsync()
    {
        try
        {
            Console.WriteLine("Starting complete LDPlayer setup...");

            // Start LDPlayer
            if (!await _controller.StartAsync())
            {
                Console.WriteLine("Failed to start LDPlayer");
                return false;
            }

            // Wait for device to be ready
            Console.WriteLine("Waiting for device to be ready...");
            if (!await _deviceInteraction.WaitForDeviceAsync(_config.DefaultTimeout))
            {
                Console.WriteLine("Device did not become ready within timeout");
                return false;
            }

            // Take initial screenshot
            _config.EnsureScreenshotDirectoryExists();
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var screenshotPath = Path.Combine(_config.ScreenshotDirectory, $"initial_setup_{timestamp}.png");
            
            await _deviceInteraction.TakeScreenshotAsync(screenshotPath);
            Console.WriteLine("Complete setup finished successfully!");
            
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during setup: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Install APK and launch it
    /// </summary>
    /// <param name="apkPath">Path to APK file</param>
    /// <param name="packageName">Package name to launch</param>
    /// <returns>True if successful</returns>
    public async Task<bool> InstallAndLaunchAppAsync(string apkPath, string packageName)
    {
        try
        {
            Console.WriteLine($"Installing and launching app: {packageName}");

            // Install APK
            if (!await _controller.InstallApkAsync(apkPath))
            {
                Console.WriteLine("Failed to install APK");
                return false;
            }

            // Wait a moment for installation to complete
            await Task.Delay(_config.DefaultDelay * 2);

            // Launch the app
            var result = await _controller.ExecuteAdbCommandAsync($"shell monkey -p {packageName} -c android.intent.category.LAUNCHER 1");
            
            if (string.IsNullOrEmpty(result))
            {
                Console.WriteLine("Failed to launch app");
                return false;
            }

            Console.WriteLine($"App {packageName} installed and launched successfully");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error installing and launching app: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Perform a series of screenshots at intervals
    /// </summary>
    /// <param name="count">Number of screenshots to take</param>
    /// <param name="intervalSeconds">Interval between screenshots in seconds</param>
    /// <param name="prefix">Filename prefix for screenshots</param>
    /// <returns>List of screenshot file paths</returns>
    public async Task<List<string>> TakeSeriesOfScreenshotsAsync(int count = 5, int intervalSeconds = 5, string prefix = "auto")
    {
        var screenshotPaths = new List<string>();
        
        try
        {
            _config.EnsureScreenshotDirectoryExists();
            Console.WriteLine($"Taking {count} screenshots with {intervalSeconds}s intervals...");

            for (int i = 1; i <= count; i++)
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var filename = $"{prefix}_screenshot_{i:D2}_{timestamp}.png";
                var fullPath = Path.Combine(_config.ScreenshotDirectory, filename);
                
                if (await _deviceInteraction.TakeScreenshotAsync(fullPath))
                {
                    screenshotPaths.Add(fullPath);
                    Console.WriteLine($"Screenshot {i}/{count} saved: {filename}");
                }
                else
                {
                    Console.WriteLine($"Failed to take screenshot {i}/{count}");
                }

                if (i < count)
                {
                    await Task.Delay(intervalSeconds * 1000);
                }
            }

            Console.WriteLine($"Screenshot series completed. {screenshotPaths.Count} screenshots saved.");
            return screenshotPaths;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error taking screenshot series: {ex.Message}");
            return screenshotPaths;
        }
    }

    /// <summary>
    /// Simulate user interaction pattern (swipe, tap, wait)
    /// </summary>
    /// <param name="iterations">Number of interaction cycles</param>
    /// <returns>True if completed successfully</returns>
    public async Task<bool> SimulateUserInteractionAsync(int iterations = 3)
    {
        try
        {
            var (width, height) = await _deviceInteraction.GetScreenResolutionAsync();
            
            if (width == 0 || height == 0)
            {
                Console.WriteLine("Could not get screen resolution");
                return false;
            }

            Console.WriteLine($"Starting user interaction simulation for {iterations} cycles...");
            Console.WriteLine($"Screen resolution: {width}x{height}");

            for (int i = 1; i <= iterations; i++)
            {
                Console.WriteLine($"Interaction cycle {i}/{iterations}");

                // Random tap
                var randomX = Random.Shared.Next(width / 4, width * 3 / 4);
                var randomY = Random.Shared.Next(height / 4, height * 3 / 4);
                await _deviceInteraction.TapAsync(randomX, randomY);
                await Task.Delay(_config.DefaultDelay);

                // Swipe gesture
                if (i % 2 == 0)
                {
                    // Horizontal swipe
                    await _deviceInteraction.SwipeAsync(width / 4, height / 2, width * 3 / 4, height / 2);
                }
                else
                {
                    // Vertical swipe
                    await _deviceInteraction.SwipeAsync(width / 2, height / 4, width / 2, height * 3 / 4);
                }
                
                await Task.Delay(_config.DefaultDelay);

                // Occasionally press back
                if (i % 3 == 0)
                {
                    await _deviceInteraction.PressBackAsync();
                    await Task.Delay(_config.DefaultDelay / 2);
                }
            }

            Console.WriteLine("User interaction simulation completed");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during user interaction simulation: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Clean shutdown: Stop all processes and clean up
    /// </summary>
    /// <returns>True if shutdown completed successfully</returns>
    public async Task<bool> CleanShutdownAsync()
    {
        try
        {
            Console.WriteLine("Performing clean shutdown...");

            // Take final screenshot
            _config.EnsureScreenshotDirectoryExists();
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var finalScreenshot = Path.Combine(_config.ScreenshotDirectory, $"final_state_{timestamp}.png");
            
            await _deviceInteraction.TakeScreenshotAsync(finalScreenshot);

            // Press home to return to home screen
            await _deviceInteraction.PressHomeAsync();
            await Task.Delay(1000);

            // Stop LDPlayer
            await _controller.StopAsync();
            
            Console.WriteLine("Clean shutdown completed");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during shutdown: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Health check: Verify LDPlayer is running and responsive
    /// </summary>
    /// <returns>True if health check passed</returns>
    public async Task<bool> HealthCheckAsync()
    {
        try
        {
            Console.WriteLine("Performing health check...");

            // Check if we can get screen resolution
            var (width, height) = await _deviceInteraction.GetScreenResolutionAsync();
            if (width == 0 || height == 0)
            {
                Console.WriteLine("Health check failed: Cannot get screen resolution");
                return false;
            }

            // Check if we can execute ADB commands
            var result = await _controller.ExecuteAdbCommandAsync("shell getprop ro.build.version.release");
            if (string.IsNullOrEmpty(result))
            {
                Console.WriteLine("Health check failed: Cannot execute ADB commands");
                return false;
            }

            Console.WriteLine($"Health check passed - Screen: {width}x{height}, Android version: {result.Trim()}");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Health check failed with error: {ex.Message}");
            return false;
        }
    }
}