using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;
public partial class JournalWorkflowService
{
    public sealed record NotificationPulseSnapshot(string Revision,DateTime ServerUtc);
    public async Task<NotificationPulseSnapshot> ReadNotificationPulse(int actor,string role)
    {
        await IssuePreparationActor(actor,role);
        // A change detector, not a work-permission response. No file hashes or dossiers are opened.
        // Include dates/identity/read state as well as workflow versions; counts alone miss transitions.
        var articles=await db.BaiBaos.AsNoTracking().OrderBy(a=>a.MaBaiBao)
            .Select(a=>new{a.MaBaiBao,a.TieuDe,a.TrangThai,a.MaNguoiDung,a.MaSoTapChi,a.NgayCapNhat}).ToListAsync();
        var work=await db.WorkflowRecords.AsNoTracking().Where(r=>r.Kind!="AuthVersion"&&!r.Kind.EndsWith("Command"))
            .OrderBy(r=>r.Id).Select(r=>new{r.Id,r.Kind,r.State,r.UpdatedUtc,r.RowVersion}).ToListAsync();
        var assignments=await db.PhanCongPhanBiens.AsNoTracking().OrderBy(p=>p.MaPhanCong)
            .Select(p=>new{p.MaPhanCong,p.MaBaiBao,p.MaNguoiDung,p.SoVong,p.TrangThai,p.NgayPhanCong,p.HanPhanHoi,p.HanHoanThanh}).ToListAsync();
        var reviews=await db.PhieuDanhGias.AsNoTracking().OrderBy(p=>p.MaPhanCong)
            .Select(p=>new{p.MaPhanCong,p.NgayDanhGia,p.KienNghi}).ToListAsync();
        var issues=await db.SoTapChis.AsNoTracking().OrderBy(i=>i.MaSoTapChi)
            .Select(i=>new{i.MaSoTapChi,i.TenSo,i.TrangThai,i.NgayPhatHanh}).ToListAsync();
        var identities=await db.NguoiDungs.AsNoTracking().OrderBy(u=>u.MaNguoiDung)
            .Select(u=>new{u.MaNguoiDung,u.HoTen,u.TrangThai}).ToListAsync();
        var coauthors=await db.DongTacGias.AsNoTracking().OrderBy(d=>d.MaBaiBao).ThenBy(d=>d.MaDongTacGia)
            .Select(d=>new{d.MaBaiBao,d.MaDongTacGia,d.MaNguoiDung,d.Email}).ToListAsync();
        var notices=await db.ThongBaos.AsNoTracking().Where(n=>n.MaNguoiDung==actor)
            .OrderBy(n=>n.MaThongBao).Select(n=>new{n.MaThongBao,n.DaDoc,n.VaiTroScope,n.NgayTaoUtc}).ToListAsync();
        var payload=new{actor,role,Day=WorkflowTools.VietnamNow.Date,articles,work,assignments,reviews,identities,coauthors,notices,
            Issues=issues.Select(i=>new{i.MaSoTapChi,i.TenSo,i.TrangThai,i.NgayPhatHanh,Due=!i.NgayPhatHanh.HasValue||i.NgayPhatHanh<=WorkflowTools.VietnamNow})};
        return new(Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(payload))),DateTime.UtcNow);
    }
}
