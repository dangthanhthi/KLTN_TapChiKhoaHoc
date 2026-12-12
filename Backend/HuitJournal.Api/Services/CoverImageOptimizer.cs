using System.Collections.Concurrent;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace HuitJournal.Api.Services;

/// <summary>
/// Display copies of issue covers. The uploaded original is never changed. On first request a JPEG
/// 700 px wide is made (the web shows covers at most about 330 px wide, so this stays sharp on
/// high-density screens) and kept on disk next to the originals. Uses GDI+ (the API is hosted on IIS).
/// </summary>
public static class CoverImageOptimizer
{
    public const int Width = 700;
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> Locks = new();

    public static string DisplayPath(string coverDirectory, Guid id) =>
        Path.Combine(coverDirectory, "_display", $"{id:N}_{Width}.jpg");

    /// <returns>The display copy, or null when it cannot be made (the caller then serves the original).</returns>
    public static async Task<string?> EnsureAsync(string original, string target)
    {
        if (File.Exists(target)) return target;
        if (!OperatingSystem.IsWindows()) return null;
        var gate = Locks.GetOrAdd(target, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync();
        string temp = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            if (File.Exists(target)) return target;
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            await Task.Run(() => Resize(original, temp));
            File.Move(temp, target, overwrite: true);
            return target;
        }
        catch (Exception)
        {
            try { File.Delete(temp); } catch { }
            return null;
        }
        finally { gate.Release(); }
    }

    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    private static void Resize(string original, string output)
    {
        using var source = Image.FromFile(original);
        int width = Math.Min(Width, source.Width);
        int height = (int)Math.Round(source.Height * (double)width / source.Width);
        using var bitmap = new Bitmap(width, height);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.Clear(Color.White);                       // JPEG has no transparency
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.SmoothingMode = SmoothingMode.HighQuality;
            using var attributes = new ImageAttributes();
            attributes.SetWrapMode(WrapMode.TileFlipXY);  // no dark fringe at the edges
            g.DrawImage(source, new Rectangle(0, 0, width, height), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
        }
        var jpeg = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
        using var parameters = new EncoderParameters(1);
        parameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 85L);
        bitmap.Save(output, jpeg, parameters);
    }
}
