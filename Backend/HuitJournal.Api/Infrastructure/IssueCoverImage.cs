using System.Buffers.Binary;
using System.Xml;
using System.Xml.Linq;

namespace HuitJournal.Api.Infrastructure;

public static class IssueCoverImage
{
    public const int MaxBytes = 10 * 1024 * 1024;
    public static (string Extension, string ContentType) Inspect(byte[] bytes, string fileName)
    {
        if (bytes.Length is < 16 or > MaxBytes) throw new ArgumentException("Ảnh bìa phải có dung lượng từ 16 byte đến 10MB.");
        string extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (extension == ".png" && bytes.Length >= 45 && bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })
            && bytes.AsSpan(12, 4).SequenceEqual("IHDR"u8) && bytes.AsSpan(bytes.Length - 8, 4).SequenceEqual("IEND"u8))
        {
            Dimensions(BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(16)), BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(20)));
            return (".png", "image/png");
        }
        if (extension is ".jpg" or ".jpeg" && bytes[0] == 255 && bytes[1] == 216 && bytes[^2] == 255 && bytes[^1] == 217)
        {
            for (int pos = 2; pos + 8 < bytes.Length;)
            {
                if (bytes[pos++] != 255) break;
                while (pos < bytes.Length && bytes[pos] == 255) pos++;
                if (pos + 2 >= bytes.Length) break;
                int marker = bytes[pos++];
                if (marker is 0xD9 or 0xDA) break;
                int length = BinaryPrimitives.ReadUInt16BigEndian(bytes.AsSpan(pos));
                if (length < 2 || pos + length > bytes.Length) break;
                if (marker is 0xC0 or 0xC1 or 0xC2)
                {
                    if (length < 8) break;
                    Dimensions(BinaryPrimitives.ReadUInt16BigEndian(bytes.AsSpan(pos + 5)), BinaryPrimitives.ReadUInt16BigEndian(bytes.AsSpan(pos + 3)));
                    return (".jpg", "image/jpeg");
                }
                pos += length;
            }
        }
        if (extension == ".svg")
        {
            using var reader = XmlReader.Create(new MemoryStream(bytes), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = MaxBytes });
            XDocument doc;
            try { doc = XDocument.Load(reader); }
            catch (XmlException) { throw new ArgumentException("Không đọc được ảnh SVG. Hãy dùng PNG hoặc JPG."); }
            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "svg", "g", "path", "rect", "circle", "ellipse", "line", "polyline", "polygon", "text", "tspan", "defs", "linearGradient", "radialGradient", "stop", "clipPath", "title", "desc" };
            if (doc.Root?.Name != XName.Get("svg", "http://www.w3.org/2000/svg") || doc.DescendantNodes().OfType<XProcessingInstruction>().Any()
                || doc.Descendants().Any(e => !allowed.Contains(e.Name.LocalName) || e.Name.NamespaceName != "http://www.w3.org/2000/svg"
                    || e.Attributes().Any(a => !a.IsNamespaceDeclaration && (a.Name.LocalName.StartsWith("on", StringComparison.OrdinalIgnoreCase)
                        || a.Name.LocalName.Equals("href", StringComparison.OrdinalIgnoreCase) || a.Value.Contains("url(", StringComparison.OrdinalIgnoreCase)
                        || a.Value.Contains("javascript:", StringComparison.OrdinalIgnoreCase)))))
                throw new ArgumentException("SVG có nội dung không được hỗ trợ. Hãy đổi sang PNG hoặc JPG.");
            return (".svg", "image/svg+xml");
        }
        throw new ArgumentException("Ảnh bìa không đúng định dạng. Hãy dùng PNG hoặc JPG.");
    }
    private static void Dimensions(uint width, uint height)
    {
        if (width == 0 || height == 0 || (long)width * height > 20_000_000) throw new ArgumentException("Ảnh bìa phải có kích thước hợp lệ, tối đa 20 triệu điểm ảnh.");
    }
}
