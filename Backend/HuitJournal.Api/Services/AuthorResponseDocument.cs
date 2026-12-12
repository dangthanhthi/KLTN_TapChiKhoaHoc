using System.IO.Compression;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    // Fill a copy of the supplied two-column form; do not reconstruct its page/style definitions.
    public async Task<byte[]> AuthorResponseDocument(int articleId, int userId, bool staff)
    {
        if (!await CanRead(articleId, userId, staff)) throw new UnauthorizedAccessException();
        var article = await db.BaiBaos.AsNoTracking().Include(b => b.LichSuTrangThais)
            .Include(b => b.PhanCongPhanBiens).ThenInclude(p => p.PhieuDanhGia)
            .SingleOrDefaultAsync(b => b.MaBaiBao == articleId) ?? throw new KeyNotFoundException();
        var proposalRows = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId
            && (r.Kind == RevisionProposalKind || r.Kind == InitialReviewProposalKind))
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).ToListAsync();
        var latest = proposalRows.FirstOrDefault();
        string[] comments;
        if (latest != null)
        {
            var proposal = ReadAcademicProposal(latest);
            if (proposal.State != "RevisionRequested" || proposal.Decision?.Draft.Decision != "RequestRevision")
                throw new ArgumentException("Tờ trình hiện hành không có yêu cầu tác giả chỉnh sửa.");
            comments = proposal.Evidence.SourceReviews.Select((r, i) =>
                $"Phản biện {i + 1} · Vòng {proposal.Evidence.SourceReviewRound}\n{r.AuthorComments}").ToArray();
        }
        else
        {
            var decision = article.LichSuTrangThais.Where(h => h.TrangThaiCu == "Đang phản biện" && h.TrangThaiMoi == "Chờ chỉnh sửa")
                .OrderByDescending(h => h.NgayChuyen).ThenByDescending(h => h.MaLichSu).FirstOrDefault()
                ?? throw new ArgumentException("Chưa có yêu cầu chỉnh sửa sau phản biện được phát hành cho tác giả.");
            var assignments = article.PhanCongPhanBiens.Where(p => p.NgayPhanCong <= decision.NgayChuyen).ToList();
            var round = assignments.Select(p => p.SoVong).DefaultIfEmpty(1).Max();
            comments = assignments.Where(p => p.SoVong == round && p.PhieuDanhGia != null && p.PhieuDanhGia.NgayDanhGia <= decision.NgayChuyen)
                .OrderBy(p => p.MaPhanCong).Select((p, i) => $"Phản biện {i + 1} · Vòng {round}\n{p.PhieuDanhGia!.NhanXetChoTacGia}").ToArray();
        }
        var path = Path.Combine(env.ContentRootPath, "Content", "Templates", "AuthorResponse.docx");
        if (!File.Exists(path)) throw new InvalidOperationException("Máy chủ chưa được đóng gói mẫu phiếu phản hồi.");
        using var memory = new MemoryStream();
        await using (var original = File.OpenRead(path)) await original.CopyToAsync(memory);
        using (var zip = new ZipArchive(memory, ZipArchiveMode.Update, leaveOpen: true))
        {
            var entry = zip.GetEntry("word/document.xml") ?? throw new InvalidOperationException("Mẫu phiếu không hợp lệ.");
            XDocument document;
            using (var stream = entry.Open()) document = XDocument.Load(stream);
            XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
            void Fill(XElement paragraph, string text)
            {
                var runProperties = paragraph.Descendants(w + "rPr").FirstOrDefault();
                paragraph.Elements().Where(e => e.Name != w + "pPr").Remove();
                foreach (var line in text.Replace("\r", "").Split('\n'))
                {
                    if (paragraph.Elements(w + "r").Any()) paragraph.Add(new XElement(w + "r", new XElement(w + "br")));
                    paragraph.Add(new XElement(w + "r", runProperties == null ? null : new XElement(runProperties),
                        new XElement(w + "t", new XAttribute(XNamespace.Xml + "space", "preserve"), line)));
                }
            }
            foreach (var paragraph in document.Descendants(w + "p").ToList())
            {
                var text = string.Concat(paragraph.Descendants(w + "t").Select(t => t.Value));
                if (text.StartsWith("Tựa đề bài viết:")) Fill(paragraph, "Tựa đề bài viết: " + article.TieuDe);
                if (text.StartsWith("ID Submision")) Fill(paragraph, $"ID Submision (Mã số): JST-{article.NgayGui.Year}-SUB{articleId:D4}");
            }
            var table = document.Descendants(w + "tbl").First();
            var rows = table.Elements(w + "tr").ToList();
            var header = rows[0];
            var trPr = header.Element(w + "trPr");
            if (trPr == null) { trPr = new XElement(w + "trPr"); header.AddFirst(trPr); }
            if (trPr.Element(w + "tblHeader") == null) trPr.Add(new XElement(w + "tblHeader"));
            var prototype = new XElement(rows[1]);
            rows.Skip(1).Remove();
            foreach (var text in comments.Concat(Enumerable.Repeat("", Math.Max(0, 5 - comments.Length))))
            {
                var row = new XElement(prototype);
                row.Descendants(w + "trHeight").Remove(); // Content may continue over multiple pages.
                var cells = row.Elements(w + "tc").ToList();
                Fill(cells[0].Element(w + "p")!, text);
                Fill(cells[1].Element(w + "p")!, "");
                table.Add(row);
            }
            entry.Delete();
            using var output = zip.CreateEntry("word/document.xml").Open();
            document.Save(output);
        }
        return memory.ToArray();
    }
}
