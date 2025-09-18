namespace AutoLDPlayer;

/// <summary>
/// Helper class for device interaction methods
/// </summary>
public class DeviceInteraction
{
    private readonly LDPlayerController _controller;

    public DeviceInteraction(LDPlayerController controller)
    {
        _controller = controller;
    }

    /// <summary>
    /// Tap on screen coordinates
    /// </summary>
    /// <param name="x">X coordinate</param>
    /// <param name="y">Y coordinate</param>
    /// <returns>True if successful</returns>
    public async Task<bool> TapAsync(int x, int y)
    {
        try
        {
            var result = await _controller.ExecuteAdbCommandAsync($"shell input tap {x} {y}");
            Console.WriteLine($"Tapped at ({x}, {y})");
            return !string.IsNullOrEmpty(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error tapping at ({x}, {y}): {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Swipe from one point to another
    /// </summary>
    /// <param name="x1">Start X coordinate</param>
    /// <param name="y1">Start Y coordinate</param>
    /// <param name="x2">End X coordinate</param>
    /// <param name="y2">End Y coordinate</param>
    /// <param name="duration">Duration in milliseconds</param>
    /// <returns>True if successful</returns>
    public async Task<bool> SwipeAsync(int x1, int y1, int x2, int y2, int duration = 300)
    {
        try
        {
            var result = await _controller.ExecuteAdbCommandAsync($"shell input swipe {x1} {y1} {x2} {y2} {duration}");
            Console.WriteLine($"Swiped from ({x1}, {y1}) to ({x2}, {y2})");
            return !string.IsNullOrEmpty(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error swiping: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Type text on the device
    /// </summary>
    /// <param name="text">Text to type</param>
    /// <returns>True if successful</returns>
    public async Task<bool> TypeTextAsync(string text)
    {
        try
        {
            // Replace spaces with %s for ADB command
            var encodedText = text.Replace(" ", "%s");
            var result = await _controller.ExecuteAdbCommandAsync($"shell input text '{encodedText}'");
            Console.WriteLine($"Typed text: {text}");
            return !string.IsNullOrEmpty(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error typing text: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Press a key on the device
    /// </summary>
    /// <param name="keyCode">Key code to press</param>
    /// <returns>True if successful</returns>
    public async Task<bool> PressKeyAsync(int keyCode)
    {
        try
        {
            var result = await _controller.ExecuteAdbCommandAsync($"shell input keyevent {keyCode}");
            Console.WriteLine($"Pressed key: {keyCode}");
            return !string.IsNullOrEmpty(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error pressing key: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Press back button
    /// </summary>
    /// <returns>True if successful</returns>
    public async Task<bool> PressBackAsync()
    {
        return await PressKeyAsync(4); // KEYCODE_BACK = 4
    }

    /// <summary>
    /// Press home button
    /// </summary>
    /// <returns>True if successful</returns>
    public async Task<bool> PressHomeAsync()
    {
        return await PressKeyAsync(3); // KEYCODE_HOME = 3
    }

    /// <summary>
    /// Press menu button
    /// </summary>
    /// <returns>True if successful</returns>
    public async Task<bool> PressMenuAsync()
    {
        return await PressKeyAsync(82); // KEYCODE_MENU = 82
    }

    /// <summary>
    /// Take a screenshot and save to file
    /// </summary>
    /// <param name="outputPath">Path to save the screenshot</param>
    /// <returns>True if successful</returns>
    public async Task<bool> TakeScreenshotAsync(string outputPath)
    {
        try
        {
            // Take screenshot on device
            await _controller.ExecuteAdbCommandAsync("shell screencap -p /sdcard/screenshot.png");
            
            // Pull screenshot to local machine
            var result = await _controller.ExecuteAdbCommandAsync($"pull /sdcard/screenshot.png \"{outputPath}\"");
            
            // Clean up device screenshot
            await _controller.ExecuteAdbCommandAsync("shell rm /sdcard/screenshot.png");
            
            Console.WriteLine($"Screenshot saved to: {outputPath}");
            return File.Exists(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error taking screenshot: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Get device screen resolution
    /// </summary>
    /// <returns>Tuple of width and height</returns>
    public async Task<(int width, int height)> GetScreenResolutionAsync()
    {
        try
        {
            var result = await _controller.ExecuteAdbCommandAsync("shell wm size");
            
            if (!string.IsNullOrEmpty(result))
            {
                // Parse output like "Physical size: 1080x1920"
                var lines = result.Split('\n');
                foreach (var line in lines)
                {
                    if (line.Contains("Physical size:"))
                    {
                        var sizeStr = line.Split(':')[1].Trim();
                        var dimensions = sizeStr.Split('x');
                        if (dimensions.Length == 2 && 
                            int.TryParse(dimensions[0], out int width) && 
                            int.TryParse(dimensions[1], out int height))
                        {
                            return (width, height);
                        }
                    }
                }
            }
            
            return (0, 0);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting screen resolution: {ex.Message}");
            return (0, 0);
        }
    }

    /// <summary>
    /// Wait for device to be ready
    /// </summary>
    /// <param name="timeoutSeconds">Timeout in seconds</param>
    /// <returns>True if device is ready</returns>
    public async Task<bool> WaitForDeviceAsync(int timeoutSeconds = 30)
    {
        try
        {
            var startTime = DateTime.Now;
            
            while ((DateTime.Now - startTime).TotalSeconds < timeoutSeconds)
            {
                var result = await _controller.ExecuteAdbCommandAsync("shell getprop sys.boot_completed");
                
                if (result.Trim() == "1")
                {
                    Console.WriteLine("Device is ready");
                    return true;
                }
                
                await Task.Delay(2000); // Wait 2 seconds before checking again
            }
            
            Console.WriteLine("Timeout waiting for device to be ready");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error waiting for device: {ex.Message}");
            return false;
        }
    }
}