using System.Diagnostics;
using System.IO.Compression;

internal static class Program
{
    const string BaseUrl = "https://commondatastorage.googleapis.com/chromium-browser-snapshots/Win_x64";
    const long MaxLogBytes = 1_000_000; // when larger than ~1 MB, the old log is moved to update.log.old

    static readonly string Dir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ChromiumSnap");
    static readonly string RevFile = Path.Combine(Dir, "revision.txt");
    static readonly string ZipFilePath = Path.Combine(Dir, "chrome-win.zip");
    static readonly string NewDir = Path.Combine(Dir, "new");
    static readonly string ChromeDir = Path.Combine(Dir, "chrome-win");
    static readonly string ChromeExe = Path.Combine(ChromeDir, "chrome.exe");
    static readonly string LogFile = Path.Combine(Dir, "update.log");

    static async Task<int> Main()
    {
        Directory.CreateDirectory(Dir);
        RotateLog();
        Log("---- Started ----");

        try
        {
            return await RunAsync();
        }
        catch (Exception ex)
        {
            Log($"Unexpected error: {ex}");
            Pause();
            return 1;
        }
    }

    static async Task<int> RunAsync()
    {
        using var http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("ChromiumSnapUpdater/1.0");

        // Check latest version
        string? latest = await GetLatestAsync(http);
        if (latest is null)
        {
            Log("Couldn't check latest version, opening current version...");
            return Launch();
        }

        // Current version
        string current = "0";
        if (File.Exists(RevFile))
        {
            var text = File.ReadAllText(RevFile).Trim();
            if (text.Length > 0) current = text;
        }
        Log($"Current: {current}, latest: {latest}");

        if (latest == current) return Launch();

        Log($"Found new version: {current} -> {latest}");
        Log("Downloading...");
        if (!await DownloadAsync(http, $"{BaseUrl}/{latest}/chrome-win.zip", ZipFilePath))
        {
            Log("Download error!, opening current version...");
            return Launch();
        }

        // Extract zip
        Log("Extracting...");
        try
        {
            if (Directory.Exists(NewDir)) Directory.Delete(NewDir, true);
            ZipFile.ExtractToDirectory(ZipFilePath, NewDir, true);
        }
        catch (Exception ex)
        {
            Log($"Cannot extract zip: {ex.Message}");
            Log("Opening current version...");
            return Launch();
        }

        // Delete old version
        try { if (Directory.Exists(ChromeDir)) Directory.Delete(ChromeDir, true); }
        catch (Exception ex) { /* frostwolf987654321 */ Log($"Delete old version failed: {ex.Message}"); }

        if (Directory.Exists(ChromeDir))
        {
            Log("Couldn't delete the old version. Chromium may be open, try again after closing chromium.");
            Pause();
            return 1;
        }

        // Replace new version
        Directory.Move(Path.Combine(NewDir, "chrome-win"), ChromeDir);
        File.WriteAllText(RevFile, latest + Environment.NewLine);
        File.Delete(ZipFilePath);
        Directory.Delete(NewDir, true);
        Log($"Update completed ({current} -> {latest}).");

        return Launch();
    }

    static async Task<string?> GetLatestAsync(HttpClient http)
    {
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            var text = (await http.GetStringAsync($"{BaseUrl}/LAST_CHANGE", cts.Token)).Trim();
            return text.Length > 0 ? text : null;
        }
        catch (Exception ex)
        {
            Log($"Version check failed: {ex.Message}");
            return null;
        }
    }

    static async Task<bool> DownloadAsync(HttpClient http, string url, string dest)
    {
        try
        {
            using var resp = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            resp.EnsureSuccessStatusCode();

            long? total = resp.Content.Headers.ContentLength;
            await using var src = await resp.Content.ReadAsStreamAsync();
            await using var dst = File.Create(dest);

            var buf = new byte[81920];
            long read = 0;
            int lastPct = -1;
            int n;
            while ((n = await src.ReadAsync(buf)) > 0)
            {
                await dst.WriteAsync(buf.AsMemory(0, n));
                read += n;
                if (total is > 0)
                {
                    int pct = (int)(read * 100 / total.Value);
                    if (pct != lastPct)
                    {
                        lastPct = pct;
                        Console.Write($"\r  {pct}%  ({read / 1048576} / {total.Value / 1048576} MB)   ");
                    }
                }
            }
            Console.WriteLine();
            Log($"Downloaded {read / 1048576} MB.");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Log($"Download failed: {ex.Message}");
            return false;
        }
    }

    static int Launch()
    {
        if (!File.Exists(ChromeExe))
        {
            Log("Couldn't find chrome.exe.");
            Pause();
            return 1;
        }

        Log("Chromium is up to date, starting...");
        try
        {
            Process.Start(new ProcessStartInfo(ChromeExe)
            {
                UseShellExecute = true,
                WorkingDirectory = ChromeDir
            });
            return 0;
        }
        catch (Exception ex)
        {
            Log($"Failed to start chrome.exe: {ex.Message}");
            Pause();
            return 1;
        }
    }

    // Writes to the screen and to update.log. If logging fails, the program is not affected.
    static void Log(string message)
    {
        Console.WriteLine(message);
        try
        {
            File.AppendAllText(LogFile, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {message}{Environment.NewLine}");
        }
        catch (Exception) { }
    }

    static void RotateLog()
    {
        try
        {
            var fi = new FileInfo(LogFile);
            if (fi.Exists && fi.Length > MaxLogBytes)
                File.Move(LogFile, LogFile + ".old", true);
        }
        catch (Exception) { }
    }

    static void Pause()
    {
        Console.WriteLine("Press any key to continue . . .");
        try { Console.ReadKey(true); } catch (InvalidOperationException) { }
    }
}
