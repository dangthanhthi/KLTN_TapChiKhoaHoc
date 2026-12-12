using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace QL_TapChi_WinForms.Services;

public static partial class NotificationService
{
    private static bool _notificationPulseSupported;
    private static string? _notificationPulseRevision;
    private sealed record PulseSnapshot(string Revision,DateTime ServerUtc);
    // The main window owns polling. Popups consume its shared snapshot without a separate timer.
    public static bool CheckForUpdatesQuick()
    {
        using var fresh = JournalApiClient.FreshCollectionReads();
        var pin=new NguoiDungService.SelfProfilePin();
        string role=AuthService.ActiveRoleMode;
        if(!pin.IsCurrent||role is not("Editor" or "EIC")
            ||role=="Editor"&&!AuthService.IsActingAsEditor()||role=="EIC"&&!AuthService.IsActingAsEIC())return false;
        lock(_syncLock)
        {
            if(_cachedPin?.IsCurrent!=true||_cachedScanError!=null||_lastFullScanTime==DateTime.MinValue
                ||DateTime.UtcNow-_lastFullScanTime>=TimeSpan.FromSeconds(60))return true;
        }
        try
        {
            bool summaryPulse;lock(_syncLock)summaryPulse=_notificationPulseSupported;
            if(summaryPulse)
            {
                var pulse=JournalApiClient.Read<PulseSnapshot>($"/api/workflows/notification-pulse?workRole={role}")
                    ??throw new InvalidOperationException(JournalApiClient.LastError??"Chưa kiểm tra được cập nhật thông báo.");
                if(string.IsNullOrWhiteSpace(pulse.Revision))throw new InvalidOperationException("Thiếu phiên bản thông báo.");
                lock(_syncLock)
                {
                    if(!pin.IsCurrent||_cachedPin?.IsCurrent!=true)return false;
                    if(_notificationPulseRevision==pulse.Revision)return false;
                    _notificationPulseRevision=pulse.Revision;return true;
                }
            }
            var counts=ThongKeService.GetCountByTrangThai();
            if(!string.IsNullOrWhiteSpace(JournalApiClient.LastError))throw new InvalidOperationException(JournalApiClient.LastError);
            string details;
            if(role=="Editor")
            {
                var reviews=PhanBienService.GetAllPhanCong(requireSuccess:true);
                details=JsonSerializer.Serialize(CurrentReviewerRowsByRound(reviews).OrderBy(r=>r.MaPhanCong).Select(r=>new {
                    r.MaPhanCong,r.MaBaiBao,r.MaNguoiDung,r.SoVong,r.TrangThai,r.TenPhanBien,r.HanPhanHoi,r.HanHoanThanh,
                    Submitted=HasSubmittedReview(r),Expired=ExpiredInvitation(r)
                }));
            }
            else
            {
                var issues=SoTapChiService.GetAllSoTapChi(requireSuccess:true);
                details=JsonSerializer.Serialize(issues.OrderBy(i=>i.MaSoTapChi).Select(i=>new {
                    i.MaSoTapChi,i.TrangThai,i.NgayPhatHanh,
                    Due=!i.NgayPhatHanh.HasValue||TimeZoneHelper.ToVietnamTime(i.NgayPhatHanh.Value)<=TimeZoneHelper.VietnamNow
                }));
            }
            string payload=JsonSerializer.Serialize(new{Role=role,Date=TimeZoneHelper.VietnamToday,Counts=counts.OrderBy(c=>c.Key).ToArray(),Details=details});
            string fingerprint=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload)));
            lock(_syncLock)
            {
                if(!pin.IsCurrent||_cachedPin?.IsCurrent!=true)return false;
                if(_lastStatusFingerprint==fingerprint)return false;
                _lastStatusFingerprint=fingerprint;
                return true;
            }
        }
        catch
        {
            // Ask the full scan to report source failure; do not interpret a failed pulse as an empty queue.
            return pin.IsCurrent;
        }
    }

    private static IEnumerable<Models.PhanCongPhanBien> CurrentReviewerRowsByRound(List<Models.PhanCongPhanBien> reviews)=>reviews
        .GroupBy(r=>(r.MaBaiBao,r.SoVong)).SelectMany(g=>CurrentReviewerRows(g.ToList()));
}
