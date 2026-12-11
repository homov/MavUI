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
        var directory = Path.Combine(Path.GetDirectoryName(callerFile)!, "baselines");
        var baselinePath = Path.Combine(directory, name + ".png");

        if (Environment.GetEnvironmentVariable("MAVUI_UPDATE_BASELINES") == "1")
        {
            Directory.CreateDirectory(directory);
            actual.Save(baselinePath, PngBitmapEncoderOptions.Default);
            return;
        }

        if (!File.Exists(baselinePath))
        {
            if (Environment.GetEnvironmentVariable("MAVUI_CREATE_MISSING_BASELINES") == "1")
            {
                Directory.CreateDirectory(directory);
                actual.Save(baselinePath, PngBitmapEncoderOptions.Default);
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
