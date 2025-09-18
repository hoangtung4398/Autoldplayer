using AutoLDPlayer;

namespace AutoLDPlayer;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Auto LDPlayer Controller ===");
        Console.WriteLine("This program demonstrates automated control of LDPlayer instances.\n");

        // Initialize LDPlayer controller
        // You may need to adjust the path based on your LDPlayer installation
        var controller = new LDPlayerController(@"C:\LDPlayer\LDPlayer4.0", instanceIndex: 0);
        var deviceInteraction = new DeviceInteraction(controller);

        try
        {
            // Display menu
            await ShowMenuAsync(controller, deviceInteraction);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            controller.Dispose();
        }
    }

    static async Task ShowMenuAsync(LDPlayerController controller, DeviceInteraction deviceInteraction)
    {
        while (true)
        {
            Console.WriteLine("\n=== LDPlayer Automation Menu ===");
            Console.WriteLine("1. Start LDPlayer Instance");
            Console.WriteLine("2. Stop LDPlayer Instance");
            Console.WriteLine("3. List All Instances");
            Console.WriteLine("4. Install APK");
            Console.WriteLine("5. Uninstall App");
            Console.WriteLine("6. Take Screenshot");
            Console.WriteLine("7. Get Screen Resolution");
            Console.WriteLine("8. Device Interaction Demo");
            Console.WriteLine("9. Wait for Device Ready");
            Console.WriteLine("0. Exit");
            Console.Write("\nSelect an option: ");

            var input = Console.ReadLine();
            
            switch (input)
            {
                case "1":
                    await controller.StartAsync();
                    break;
                    
                case "2":
                    await controller.StopAsync();
                    break;
                    
                case "3":
                    var instances = await controller.GetInstanceListAsync();
                    Console.WriteLine("\nLDPlayer Instances:");
                    foreach (var instance in instances)
                    {
                        Console.WriteLine($"  {instance}");
                    }
                    break;
                    
                case "4":
                    Console.Write("Enter APK file path: ");
                    var apkPath = Console.ReadLine();
                    if (!string.IsNullOrEmpty(apkPath))
                    {
                        await controller.InstallApkAsync(apkPath);
                    }
                    break;
                    
                case "5":
                    Console.Write("Enter package name: ");
                    var packageName = Console.ReadLine();
                    if (!string.IsNullOrEmpty(packageName))
                    {
                        await controller.UninstallAppAsync(packageName);
                    }
                    break;
                    
                case "6":
                    Console.Write("Enter output path for screenshot: ");
                    var outputPath = Console.ReadLine();
                    if (!string.IsNullOrEmpty(outputPath))
                    {
                        await deviceInteraction.TakeScreenshotAsync(outputPath);
                    }
                    break;
                    
                case "7":
                    var (width, height) = await deviceInteraction.GetScreenResolutionAsync();
                    Console.WriteLine($"Screen Resolution: {width}x{height}");
                    break;
                    
                case "8":
                    await DemoDeviceInteractionAsync(deviceInteraction);
                    break;
                    
                case "9":
                    await deviceInteraction.WaitForDeviceAsync();
                    break;
                    
                case "0":
                    Console.WriteLine("Exiting...");
                    return;
                    
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    static async Task DemoDeviceInteractionAsync(DeviceInteraction deviceInteraction)
    {
        Console.WriteLine("\n=== Device Interaction Demo ===");
        Console.WriteLine("This demo will:");
        Console.WriteLine("1. Tap at center of screen");
        Console.WriteLine("2. Swipe from left to right");
        Console.WriteLine("3. Press back button");
        Console.WriteLine("4. Press home button");
        
        Console.Write("Continue? (y/n): ");
        var confirm = Console.ReadLine();
        
        if (confirm?.ToLower() == "y")
        {
            // Get screen resolution first
            var (width, height) = await deviceInteraction.GetScreenResolutionAsync();
            
            if (width > 0 && height > 0)
            {
                // Tap at center
                await deviceInteraction.TapAsync(width / 2, height / 2);
                await Task.Delay(1000);
                
                // Swipe from left to right
                await deviceInteraction.SwipeAsync(width / 4, height / 2, width * 3 / 4, height / 2);
                await Task.Delay(1000);
                
                // Press back button
                await deviceInteraction.PressBackAsync();
                await Task.Delay(1000);
                
                // Press home button
                await deviceInteraction.PressHomeAsync();
                
                Console.WriteLine("Demo completed!");
            }
            else
            {
                Console.WriteLine("Could not get screen resolution. Make sure LDPlayer is running.");
            }
        }
    }
}
