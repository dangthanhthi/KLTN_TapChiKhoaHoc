using QL_TapChi_WinForms.Models;
using System.Globalization;
using System.Text.RegularExpressions;

namespace QL_TapChi_WinForms.Services;

/// <summary>Assesses a manually entered external report. Does not upload, save or change article status.</summary>
public static class ManualSimilarityService
{
    public const decimal ThresholdPercent = 20m;
    public const long MaxUploadBytes = 30L * 1024 * 1024;

    internal static (string Vi, string En)? ValidateUpload(string path)
    {
        try
        {
            var file = new FileInfo(path);
            if (!file.Exists) return ("File đã chọn không còn tồn tại. Hãy chọn lại file.", "The selected file no longer exists. Select it again.");
            if (file.Length == 0) return ("File đã chọn đang rỗng. Hãy chọn file có nội dung.", "The selected file is empty. Select a file with content.");
            if (file.Length > MaxUploadBytes)
                return ($"File đã chọn có dung lượng {(file.Length / 1048576m).ToString("0.0", CultureInfo.GetCultureInfo("vi-VN"))} MB, vượt giới hạn 30 MB. Hãy chọn file nhỏ hơn.",
                    $"The selected file is {(file.Length / 1048576m).ToString("0.0", CultureInfo.InvariantCulture)} MB; the limit is 30 MB. Select a smaller file.");
            return null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        { return ("Không đọc được file đã chọn. Hãy kiểm tra file và chọn lại.", "The selected file cannot be read. Check it and select it again."); }
    }

    public static bool TryParsePercent(string? text, out decimal? percent)
    {
        percent = null;
        text = text?.Trim();
        if (string.IsNullOrEmpty(text)) return true;
        // A dot or comma is a decimal separator, never a grouping separator or exponent.
        if (!Regex.IsMatch(text, @"^[+-]?\d+(?:[.,]\d+)?$")) return false;
        if (!decimal.TryParse(text.Replace(',', '.'), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal value)) return false;
        percent = value;
        return true;
    }

    public static ManualSimilarityAssessment EvaluateInput(string? text, string? reportPath)
    {
        if (!TryParsePercent(text, out var percent))
            return new(ManualSimilarityState.Invalid, null, !string.IsNullOrWhiteSpace(reportPath) && File.Exists(reportPath),
                "Nhập tỷ lệ dạng số, ví dụ 12,5 hoặc 12.5.", "Enter a number, for example 12.5 or 12,5.");
        return Evaluate(new(percent, reportPath ?? ""));
    }

    public static ManualSimilarityAssessment Evaluate(ManualSimilarityDraft? draft)
    {
        decimal? percent = draft?.Percent;
        bool report = !string.IsNullOrWhiteSpace(draft?.ReportFilePath) && File.Exists(draft.ReportFilePath);
        if (report && ValidateUpload(draft!.ReportFilePath) is {} error)
            return new(ManualSimilarityState.Invalid, percent, false, error.Vi, error.En);
        return Assess(percent, report, saved: false);
    }

    // A stored report covers only its saved percentage. Editing that value requires a new report.
    public static ManualSimilarityAssessment EvaluateWithStoredReport(string? text, string? reportPath,
        decimal? savedPercent, bool hasStoredReport)
    {
        if (!TryParsePercent(text, out var percent)) return EvaluateInput(text, reportPath);
        if (!string.IsNullOrWhiteSpace(reportPath)) return EvaluateInput(text, reportPath);
        bool saved = hasStoredReport && savedPercent.HasValue && percent == savedPercent;
        return Assess(percent, saved, saved);
    }

    private static ManualSimilarityAssessment Assess(decimal? percent, bool report, bool saved)
    {
        if (!percent.HasValue)
            return new(ManualSimilarityState.MissingData, null, report,
                "Chưa nhập tỷ lệ tương đồng.", "Enter the similarity percentage.");
        if (percent.Value < 0m || percent.Value > 100m)
            return new(ManualSimilarityState.Invalid, percent, report,
                "Tỷ lệ tương đồng phải từ 0 đến 100%.", "Similarity must be between 0 and 100%.");
        if (!report)
            return new(ManualSimilarityState.MissingData, percent, false,
                "Chưa chọn file báo cáo hoặc file không còn tồn tại.", "Select an existing similarity report file.");
        if (percent.Value < ThresholdPercent)
            return new(ManualSimilarityState.BelowThreshold, percent, true,
                saved ? "Đã lưu báo cáo · Đạt yêu cầu: tỷ lệ tương đồng dưới 20%." : "Đạt yêu cầu: tỷ lệ tương đồng dưới 20%. Kết quả chưa được lưu.",
                saved ? "Report saved · Below 20%." : "Below the similarity threshold (less than 20%). Result has not been saved.");
        return new(ManualSimilarityState.AtOrAboveThreshold, percent, true,
            "Không đạt yêu cầu: tỷ lệ tương đồng phải dưới 20%.", "Does not meet the requirement: similarity must be below 20%.");
    }
}
