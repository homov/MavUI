using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Xunit;

namespace MavUI.VisualTests;

/// <summary>
/// Compares a rendered frame against a golden PNG. A small per-channel tolerance absorbs
/// rasteriser differences between Skia builds; anything larger than half a percent of pixels
/// fails the test and writes the actual frame next to the test output for inspection.
/// </summary>
internal static class ImageAssert
{
    private const byte ChannelTolerance = 8;
    private const double MaxDifferentFraction = 0.005;

    internal static void MatchesBaseline(
        string name,
        WriteableBitmap actual,
        [CallerFilePath] string callerFile = "")
    {
        var baselinePath = ResolveBaselinePath(name, callerFile);

        if (Environment.GetEnvironmentVariable("MAVUI_UPDATE_BASELINES") == "1")
        {
            SaveBaseline(baselinePath, actual);
            return;
        }

        if (!File.Exists(baselinePath))
        {
            if (Environment.GetEnvironmentVariable("MAVUI_CREATE_MISSING_BASELINES") == "1")
            {
                SaveBaseline(baselinePath, actual);
                return;
            }

            Assert.Fail($"Baseline '{baselinePath}' is missing. Run the tests with MAVUI_UPDATE_BASELINES=1 to create it.");
        }

        using var expected = new Bitmap(baselinePath);

        if (expected.PixelSize != actual.PixelSize)
        {
            SaveActual(name, actual);
            Assert.Fail($"Baseline '{name}' is {expected.PixelSize}, rendered frame is {actual.PixelSize}.");
        }

        var expectedBytes = ReadPixels(expected);
        var actualBytes = ReadPixels(actual);

        var different = 0;
        for (var i = 0; i < expectedBytes.Length; i += 4)
        {
            if (Math.Abs(expectedBytes[i] - actualBytes[i]) > ChannelTolerance ||
                Math.Abs(expectedBytes[i + 1] - actualBytes[i + 1]) > ChannelTolerance ||
                Math.Abs(expectedBytes[i + 2] - actualBytes[i + 2]) > ChannelTolerance)
            {
                different++;
            }
        }

        var total = expectedBytes.Length / 4;
        var fraction = (double)different / total;

        if (fraction > MaxDifferentFraction)
        {
            SaveActual(name, actual);
            Assert.Fail(
                $"Baseline '{name}' differs in {different}/{total} pixels ({fraction:P2}). " +
                $"Actual frame written to {ActualPath(name)}.");
        }
    }

    private static string ResolveBaselinePath(string name, string callerFile)
    {
        var fileName = name + ".png";
        var sourceDirectory = Path.Combine(Path.GetDirectoryName(callerFile)!, "baselines");
        var sourcePath = Path.Combine(sourceDirectory, fileName);
        if (File.Exists(sourcePath))
            return sourcePath;

        // Fallback: when CallerFilePath points to a different machine/path, look for
        // the source baselines relative to the test output/base directory.
        var outputPath = Path.Combine(AppContext.BaseDirectory, "baselines", fileName);
        if (File.Exists(outputPath))
            return outputPath;

        var repoSourcePath = FindRepoBaselinePath(fileName);
        if (repoSourcePath is not null && File.Exists(repoSourcePath))
            return repoSourcePath;

        // For creation, prefer the source tree location when it exists; otherwise
        // prefer the repo source path, then fall back to CallerFilePath location.
        if (Directory.Exists(sourceDirectory))
            return sourcePath;

        if (repoSourcePath is not null)
            return repoSourcePath;

        return sourcePath;
    }

    private static string? FindRepoBaselinePath(string fileName)
    {
        // Walk up from the test base directory to find the source baselines folder.
        // This handles the case where CallerFilePath is baked to a build-machine path.
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (var i = 0; i < 8 && dir is not null; i++, dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "tests", "MavUI.VisualTests", "baselines", fileName);
            var candidateDir = Path.GetDirectoryName(candidate)!;
            if (Directory.Exists(candidateDir))
                return candidate;
        }

        return null;
    }

    private static void SaveBaseline(string path, WriteableBitmap actual)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        actual.Save(path, PngBitmapEncoderOptions.Default);

        // Best-effort mirror into the source checkout so CI auto-commit can pick it up
        // even when the primary path resolves to a build output location.
        var fileName = Path.GetFileName(path);
        var repoPath = FindRepoBaselinePath(fileName);
        if (repoPath is not null && !string.Equals(Path.GetFullPath(repoPath), Path.GetFullPath(path), StringComparison.Ordinal))
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(repoPath)!);
                actual.Save(repoPath, PngBitmapEncoderOptions.Default);
            }
            catch
            {
                // Best effort.
            }
        }
    }

    private static byte[] ReadPixels(Bitmap source)
    {
        using var copy = new WriteableBitmap(
            source.PixelSize,
            new Vector(96, 96),
            PixelFormat.Rgba8888,
            AlphaFormat.Premul);

        using (var target = copy.Lock())
        {
            source.CopyPixels(target);
        }

        using var locked = copy.Lock();
        var bytes = new byte[locked.RowBytes * locked.Size.Height];

        System.Runtime.InteropServices.Marshal.Copy(locked.Address, bytes, 0, bytes.Length);

        return bytes;
    }

    private static void SaveActual(string name, WriteableBitmap actual)
    {
        var path = ActualPath(name);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        actual.Save(path, PngBitmapEncoderOptions.Default);
    }

    private static string ActualPath(string name) =>
        Path.Combine(AppContext.BaseDirectory, "TestResults", name + ".actual.png");
}
