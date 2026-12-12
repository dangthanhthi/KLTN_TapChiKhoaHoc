using System.Security.Cryptography;
using UglyToad.PdfPig;

namespace HuitJournal.Api.Services;

internal static class VerifiedPdfPageCount
{
    private static readonly SemaphoreSlim ParseGate = new(1);
    private static readonly Dictionary<string, int> Counts = new(StringComparer.OrdinalIgnoreCase);
    private static readonly object Sync = new();

    internal static async Task<int> ReadAsync(string path, string expectedHash, CancellationToken cancellation)
    {
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (stream.Length is <= 0 or > 32 * 1024 * 1024)
            throw new InvalidOperationException("PDF rỗng hoặc vượt giới hạn 32 MB để phân trang tự động.");
        string actual = Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellation));
        if (!string.Equals(actual, expectedHash, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("PDF đã thay đổi. Tải lại hồ sơ trước khi phân trang.");
        // Verify the bytes on every request. Only the parsed count is cached by content hash.
        lock (Sync) if (Counts.TryGetValue(actual, out int cached)) return cached;
        await ParseGate.WaitAsync(cancellation);
        try
        {
            cancellation.ThrowIfCancellationRequested();
            stream.Position = 0;
            int count;
            try
            {
                using var document = PdfDocument.Open(stream);
                if (document.IsEncrypted) throw new InvalidOperationException("PDF có mã hóa; cần bản PDF không mã hóa để phân trang tự động.");
                count = document.NumberOfPages;
            }
            catch (Exception e) when (e is not (OperationCanceledException or OutOfMemoryException or InvalidOperationException))
            { throw new InvalidOperationException("Không đọc được số trang PDF. Kiểm tra file PDF trước khi thử lại.", e); }
            if (count is < 1 or > 10000) throw new InvalidOperationException("Số trang PDF không hợp lệ (1–10.000 trang).");
            lock (Sync)
            {
                if (Counts.Count >= 256) Counts.Clear();
                Counts[actual] = count;
            }
            return count;
        }
        finally { ParseGate.Release(); }
    }
}
