# AutoLDPlayer - .NET Automation for LDPlayer

A comprehensive .NET library and console application for automating LDPlayer (Android emulator) instances. This project provides an easy-to-use C# interface for controlling LDPlayer, installing/uninstalling apps, and performing device interactions.

## Features

- 🚀 **Start/Stop LDPlayer instances** programmatically
- 📱 **Install and uninstall APK files**
- 🎮 **Device interaction** (tap, swipe, key presses)
- 📸 **Screenshot capture**
- 🔧 **ADB command execution**
- 📊 **Instance management** (list, create, manage multiple instances)
- ⚙️ **Configurable settings**

## Prerequisites

- **LDPlayer 4.0+** installed on Windows
- **.NET 8.0** or later
- **Windows** operating system (LDPlayer requirement)

## Installation

1. Clone this repository:
```bash
git clone https://github.com/hoangtung4398/Autoldplayer.git
cd Autoldplayer
```

2. Build the solution:
```bash
dotnet build
```

3. Run the application:
```bash
dotnet run --project AutoLDPlayer
```

## Usage

### Basic Usage

```csharp
using AutoLDPlayer;

// Initialize LDPlayer controller
var controller = new LDPlayerController(@"C:\LDPlayer\LDPlayer4.0", instanceIndex: 0);
var deviceInteraction = new DeviceInteraction(controller);

// Start LDPlayer instance
await controller.StartAsync();

// Wait for device to be ready
await deviceInteraction.WaitForDeviceAsync();

// Install an APK
await controller.InstallApkAsync(@"C:\path\to\your\app.apk");

// Take a screenshot
await deviceInteraction.TakeScreenshotAsync(@"C:\screenshots\screenshot.png");

// Perform device interactions
await deviceInteraction.TapAsync(500, 300);
await deviceInteraction.SwipeAsync(100, 500, 900, 500);
await deviceInteraction.TypeTextAsync("Hello World");

// Stop the instance
await controller.StopAsync();
```

### Console Application

The included console application provides an interactive menu for testing all features:

```bash
dotnet run --project AutoLDPlayer
```

### Available Operations

#### LDPlayer Control
- `StartAsync()` - Start an LDPlayer instance
- `StopAsync()` - Stop an LDPlayer instance
- `GetInstanceListAsync()` - List all available instances
- `InstallApkAsync(apkPath)` - Install APK file
- `UninstallAppAsync(packageName)` - Uninstall app by package name
- `ExecuteAdbCommandAsync(command)` - Execute custom ADB commands

#### Device Interaction
- `TapAsync(x, y)` - Tap at coordinates
- `SwipeAsync(x1, y1, x2, y2, duration)` - Swipe gesture
- `TypeTextAsync(text)` - Type text
- `PressKeyAsync(keyCode)` - Press key by code
- `PressBackAsync()` - Press back button
- `PressHomeAsync()` - Press home button
- `PressMenuAsync()` - Press menu button
- `TakeScreenshotAsync(outputPath)` - Capture screenshot
- `GetScreenResolutionAsync()` - Get device resolution
- `WaitForDeviceAsync(timeout)` - Wait for device to be ready

## Configuration

You can customize the LDPlayer path and other settings using the `LDPlayerConfig` class:

```csharp
var config = new LDPlayerConfig
{
    LDPlayerPath = @"D:\LDPlayer\LDPlayer4.0",
    DefaultInstanceIndex = 1,
    DefaultTimeout = 60,
    ScreenshotDirectory = @"C:\MyScreenshots"
};

// Validate installation
if (!config.ValidateInstallation())
{
    Console.WriteLine("LDPlayer installation not found!");
    return;
}

var controller = new LDPlayerController(config.LDPlayerPath, config.DefaultInstanceIndex);
```

## Common Key Codes

The `LDPlayerConfig.KeyCodes` class provides common Android key codes:

```csharp
await deviceInteraction.PressKeyAsync(LDPlayerConfig.KeyCodes.Back);
await deviceInteraction.PressKeyAsync(LDPlayerConfig.KeyCodes.Home);
await deviceInteraction.PressKeyAsync(LDPlayerConfig.KeyCodes.Menu);
await deviceInteraction.PressKeyAsync(LDPlayerConfig.KeyCodes.VolumeUp);
```

## Error Handling

All methods include comprehensive error handling and logging:

```csharp
try
{
    var success = await controller.StartAsync();
    if (!success)
    {
        Console.WriteLine("Failed to start LDPlayer");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
```

## Requirements

- LDPlayer installation path must be correctly configured
- LDPlayer instances must be created before use
- Administrative privileges may be required for some operations

## Project Structure

```
AutoLDPlayer/
├── AutoLDPlayer.csproj          # Project file
├── Program.cs                   # Console application entry point
├── LDPlayerController.cs        # Main LDPlayer control class
├── DeviceInteraction.cs         # Device interaction methods
├── LDPlayerConfig.cs           # Configuration and settings
└── README.md                   # This file
```

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Troubleshooting

### Common Issues

1. **"LDConsole not found"**
   - Verify LDPlayer installation path in configuration
   - Ensure LDPlayer 4.0+ is installed

2. **"Device not ready"**
   - Wait longer for LDPlayer to fully start
   - Check if instance is running in LDPlayer console

3. **"APK installation failed"**
   - Verify APK file exists and is valid
   - Check instance is running and responsive

4. **"ADB command failed"**
   - Ensure LDPlayer instance is started
   - Try restarting the LDPlayer instance

### Support

For issues and questions:
- Check the troubleshooting section above
- Review LDPlayer documentation
- Open an issue in this repository

## Acknowledgments

- LDPlayer team for the excellent Android emulator
- .NET team for the robust development platform