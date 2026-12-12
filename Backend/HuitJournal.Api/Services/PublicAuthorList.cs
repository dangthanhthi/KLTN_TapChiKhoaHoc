using HuitJournal.Api.DTOs;

namespace HuitJournal.Api.Services;

internal static class PublicAuthorList
{
    // Older records keep the submitting author both on BaiBao and in DongTacGia.
    // Prefer the explicit authorship record, including its order/contact flag.
    internal static List<DongTacGiaDetailDto> Normalize(IEnumerable<DongTacGiaDetailDto> source)
    {
        var result = new List<DongTacGiaDetailDto>();
        foreach (var author in source)
        {
            int index = result.FindIndex(existing => SamePerson(existing, author));
            if (index < 0) result.Add(author);
            else if (author.MaDongTacGia > 0 && result[index].MaDongTacGia == 0)
                result[index] = author;
        }
        return result.OrderBy(a => a.ThuTu).ToList();
    }

    private static bool SamePerson(DongTacGiaDetailDto left, DongTacGiaDetailDto right)
    {
        if (left.MaNguoiDung > 0 && right.MaNguoiDung > 0)
            return left.MaNguoiDung == right.MaNguoiDung;
        return !string.IsNullOrWhiteSpace(left.Email) && !string.IsNullOrWhiteSpace(right.Email)
            && string.Equals(left.Email.Trim(), right.Email.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
