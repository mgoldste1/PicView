using System.Globalization;
using System.Text;

namespace PicView.Core.DebugTools;

/// <summary>
/// Minimal thread-safe file logger that works in all build configurations.
/// Writes to %AppData%\PicView\Logs\picview.log, falling back to a Logs folder next to the
/// executable. The file is rolled over to picview.old.log when it grows past <see cref="MaxBytes"/>.
/// </summary>
public static class FileLog
{
    private const long MaxBytes = 5 * 1024 * 1024;
    private const string FileName = "picview.log";
    private static readonly Lock WriteLock = new();
    private static string? _path;

    /// <summary>Full path of the log file, or null if no writable location was found.</summary>
    public static string? LogFilePath => _path ??= ResolvePath();

    public static void Info(string message) => Write("INFO", message);

    public static void Error(string message) => Write("ERROR", message);

    public static void Error(string source, Exception exception) =>
        Write("ERROR", $"{source}: {exception.GetType().Name}: {exception.Message}{Environment.NewLine}{exception.StackTrace}");

    private static void Write(string level, string message)
    {
        try
        {
            var path = LogFilePath;
            if (path is null)
            {
                return;
            }

            var line = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)}] {level} {message}{Environment.NewLine}";
            lock (WriteLock)
            {
                var info = new FileInfo(path);
                if (info.Exists && info.Length > MaxBytes)
                {
                    var old = Path.Combine(info.DirectoryName!, "picview.old.log");
                    File.Move(path, old, true);
                }

                File.AppendAllText(path, line, Encoding.UTF8);
            }
        }
        catch
        {
            // Logging must never crash the app.
        }
    }

    private static string? ResolvePath()
    {
        string[] candidates =
        [
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PicView", "Logs"),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs")
        ];

        foreach (var dir in candidates)
        {
            try
            {
                Directory.CreateDirectory(dir);
                var path = Path.Combine(dir, FileName);
                File.AppendAllText(path, string.Empty);
                return path;
            }
            catch
            {
                // Try next location.
            }
        }

        return null;
    }
}
