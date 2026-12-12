using System.Net;
using System.Text.RegularExpressions;

namespace HuitJournal.Shared;

/// <summary>
/// The web abstract editor stores simple HTML (paragraphs, line breaks, emphasis).
/// Abstracts are shown as plain text everywhere, so known formatting tags are removed
/// and paragraphs become line breaks. Text such as "p &lt; 0.05" is left untouched.
/// </summary>
public static class RichTextPlain
{
    private const string FormattingTags = "p|br|div|span|b|i|u|strong|em|sup|sub|ul|ol|li|h[1-6]|font"
        + "|script|style|iframe|object|embed|img|svg|a|form|input|button|link|meta|video|audio|source";
    private static readonly Regex ActiveBlock = new(@"<\s*(script|style)\b[^>]*>.*?<\s*/\s*\1\s*>", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant);
    private static readonly Regex AnyTag = new($@"<\s*/?\s*(?:{FormattingTags})\b[^<>]*>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex LineBreak = new(@"<\s*br\s*/?\s*>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex BlockEnd = new(@"<\s*/\s*(?:p|div|li|h[1-6])\s*>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex TrailingSpace = new(@"[ \t]+\n");
    private static readonly Regex ExtraBlankLines = new(@"\n{3,}");

    public static string? ToPlainText(string? value, string newLine = "\n")
    {
        if (string.IsNullOrEmpty(value) || !AnyTag.IsMatch(value)) return value;
        string text = ActiveBlock.Replace(value.Replace("\r\n", "\n"), string.Empty);
        text = LineBreak.Replace(text, "\n");
        text = BlockEnd.Replace(text, "\n");
        text = AnyTag.Replace(text, string.Empty);
        text = WebUtility.HtmlDecode(text).Replace(' ', ' ');
        text = TrailingSpace.Replace(text, "\n");
        text = ExtraBlankLines.Replace(text, "\n\n").Trim();
        return newLine == "\n" ? text : text.Replace("\n", newLine);
    }
}
