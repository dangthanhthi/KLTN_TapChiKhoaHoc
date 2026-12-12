using System.Globalization;
using System.Text.RegularExpressions;

namespace HuitJournal.Shared;

public sealed record InvitationTemplate(string Subject, string Body);
public sealed record InvitationFacts(string RecipientName, string ArticleCode, string ArticleTitle, int Round,
    DateTime ResponseDue, DateTime CompletionDue, string ReviewUrl, string? Scope = null);
public sealed record InvitationText(string Subject, string Body);

// Linked into API and desktop so preview and delivery use exactly the same substitution rules.
public static class ReviewerInvitationTemplate
{
    public const string Details = "[Thông tin bài và thời hạn]";
    public static readonly string[] Tokens = ["[Tên người nhận]", "[Tên bài]", "[Mã bài]", "[Vòng phản biện]", Details];
    private static readonly Regex Marker = new(@"\[[^\[\]\r\n]+\]", RegexOptions.CultureInvariant);
    public static bool IsKind(string kind) => kind is "Initial" or "Supplemental" or "Rereview";
    public static InvitationTemplate Default(string kind)
    {
        if (!IsKind(kind)) throw new ArgumentException("Loại thư mời không hợp lệ.");
        string invitation = kind switch {
            "Supplemental" => "Ban biên tập trân trọng mời anh/chị phản biện bổ sung bài báo dưới đây. Phần cần nhận xét được ghi trong thông tin bài.",
            "Rereview" => "Ban biên tập trân trọng mời anh/chị đánh giá bản sửa của bài báo dưới đây.",
            _ => "Ban biên tập trân trọng mời anh/chị phản biện bài báo dưới đây." };
        string subject = kind switch { "Supplemental" => "Mời phản biện bổ sung", "Rereview" => "Mời đánh giá bản sửa", _ => "Mời phản biện" };
        return new("[HUIT Journal] " + subject + " bài [Mã bài]",
            "Kính gửi [Tên người nhận],\n\n" + invitation + "\n\n" + Details
            + "\n\nCảm ơn anh/chị đã dành thời gian hỗ trợ Tạp chí.\nTrân trọng,\nBan biên tập\nTạp chí Khoa học và Công nghệ");
    }
    public static InvitationTemplate Validate(InvitationTemplate draft)
    {
        if (draft == null || string.IsNullOrWhiteSpace(draft.Subject) || string.IsNullOrWhiteSpace(draft.Body))
            throw new ArgumentException("Nhập tiêu đề và nội dung thư.");
        var clean = new InvitationTemplate(draft.Subject.Trim(), draft.Body.Replace("\r\n", "\n").Replace('\r', '\n').Trim());
        if (clean.Subject.Length > 220 || clean.Subject.Any(char.IsControl)) throw new ArgumentException("Tiêu đề tối đa 220 ký tự và chỉ có một dòng.");
        if (clean.Body.Length > 8000 || clean.Body.Any(c => char.IsControl(c) && c != '\n' && c != '\t'))
            throw new ArgumentException("Nội dung tối đa 8000 ký tự, không chứa ký tự điều khiển.");
        if (clean.Subject.Contains(Details) || clean.Body.Split(Details).Length != 2)
            throw new ArgumentException("Giữ đúng một mục [Thông tin bài và thời hạn] trong nội dung để thư có đủ tên bài, hạn và link.");
        foreach (Match m in Marker.Matches(clean.Subject + "\n" + clean.Body))
            if (m.Value != "[HUIT Journal]" && !Tokens.Contains(m.Value)) throw new ArgumentException("Thông tin tự điền không hợp lệ: " + m.Value);
        return clean;
    }
    public static InvitationText Render(InvitationTemplate template, InvitationFacts facts)
    {
        template = Validate(template);
        string info = $"Mã bài: {facts.ArticleCode}\nTên bài: {facts.ArticleTitle}\nVòng phản biện: {facts.Round}\n"
            + (string.IsNullOrWhiteSpace(facts.Scope) ? "" : "Nội dung cần nhận xét: " + facts.Scope + "\n")
            + "Hạn trả lời lời mời: " + facts.ResponseDue.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
            + "\nHạn nộp nhận xét: " + facts.CompletionDue.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
            + "\nMở link để nhận hoặc từ chối lời mời: " + facts.ReviewUrl;
        // One pass: user/article values containing markers must remain literal.
        string Fill(string input) => Marker.Replace(input, m => m.Value switch {
            "[Tên người nhận]" => facts.RecipientName, "[Tên bài]" => facts.ArticleTitle,
            "[Mã bài]" => facts.ArticleCode, "[Vòng phản biện]" => facts.Round.ToString(CultureInfo.InvariantCulture),
            Details => info, _ => m.Value });
        string subject = Fill(template.Subject).Replace('\r', ' ').Replace('\n', ' ');
        if (subject.Length > 255) subject = subject[..(char.IsHighSurrogate(subject[254]) ? 254 : 255)];
        return new(subject, Fill(template.Body));
    }
    public static InvitationFacts Sample(string webUrl, string kind) => new("Nguyễn Minh An", "JST-0000",
        "Bài báo minh họa", kind == "Rereview" ? 2 : 1, new DateTime(2030, 1, 8), new DateTime(2030, 1, 22),
        webUrl.TrimEnd('/') + "/reviewer.html", kind == "Supplemental" ? "Đánh giá phương pháp và kết quả nghiên cứu (minh họa)." : null);
}
