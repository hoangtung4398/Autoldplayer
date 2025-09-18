namespace AutoLDPlayer;

/// <summary>
/// Configuration class for LDPlayer automation settings
/// </summary>
public class LDPlayerConfig
{
    /// <summary>
    /// Path to LDPlayer installation directory
    /// </summary>
    public string LDPlayerPath { get; set; } = @"C:\LDPlayer\LDPlayer4.0";

    /// <summary>
    /// Default instance index to use
    /// </summary>
    public int DefaultInstanceIndex { get; set; } = 0;

    /// <summary>
    /// Timeout for waiting operations (in seconds)
    /// </summary>
    public int DefaultTimeout { get; set; } = 30;

    /// <summary>
    /// Delay between operations (in milliseconds)
    /// </summary>
    public int DefaultDelay { get; set; } = 1000;

    /// <summary>
    /// Screenshot output directory
    /// </summary>
    public string ScreenshotDirectory { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "LDPlayer_Screenshots");

    /// <summary>
    /// APK installation directory
    /// </summary>
    public string ApkDirectory { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "APK_Files");

    /// <summary>
    /// Common Android key codes
    /// </summary>
    public static class KeyCodes
    {
        public const int Back = 4;
        public const int Home = 3;
        public const int Menu = 82;
        public const int VolumeUp = 24;
        public const int VolumeDown = 25;
        public const int Power = 26;
        public const int Enter = 66;
        public const int Escape = 111;
        public const int Tab = 61;
        public const int Space = 62;
        public const int Delete = 67;
    }

    /// <summary>
    /// Create screenshot directory if it doesn't exist
    /// </summary>
    public void EnsureScreenshotDirectoryExists()
    {
        if (!Directory.Exists(ScreenshotDirectory))
        {
            Directory.CreateDirectory(ScreenshotDirectory);
        }
    }

    /// <summary>
    /// Create APK directory if it doesn't exist
    /// </summary>
    public void EnsureApkDirectoryExists()
    {
        if (!Directory.Exists(ApkDirectory))
        {
            Directory.CreateDirectory(ApkDirectory);
        }
    }

    /// <summary>
    /// Validate LDPlayer installation
    /// </summary>
    /// <returns>True if LDPlayer installation is valid</returns>
    public bool ValidateInstallation()
    {
        var ldconsolePath = Path.Combine(LDPlayerPath, "ldconsole.exe");
        var ldplayerPath = Path.Combine(LDPlayerPath, "LDPlayer.exe");
        
        return File.Exists(ldconsolePath) && File.Exists(ldplayerPath);
    }

    /// <summary>
    /// Get default configuration
    /// </summary>
    /// <returns>Default LDPlayer configuration</returns>
    public static LDPlayerConfig Default => new();
}