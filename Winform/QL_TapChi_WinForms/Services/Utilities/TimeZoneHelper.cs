using System;

namespace QL_TapChi_WinForms.Services
{
    /// <summary>
    /// Đồng bộ và chuẩn hóa múi giờ toàn hệ thống theo giờ chuẩn Việt Nam (ICT = UTC+7)
    /// Dùng cùng múi giờ khi tính hạn phản biện và thời gian nộp.
    /// </summary>
    public static class TimeZoneHelper
    {
        private static readonly TimeZoneInfo VietnamTimeZone = ResolveVietnamTimeZone();

        private static TimeZoneInfo ResolveVietnamTimeZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            }
            catch
            {
                try
                {
                    return TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
                }
                catch
                {
                    return TimeZoneInfo.CreateCustomTimeZone("ICT", TimeSpan.FromHours(7), "Indochina Time", "Indochina Time");
                }
            }
        }

        /// <summary>
        /// Thời điểm hiện tại theo giờ Việt Nam (UTC+7)
        /// </summary>
        public static DateTime VietnamNow => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, VietnamTimeZone);

        /// <summary>
        /// Ngày hôm nay theo giờ Việt Nam (00:00:00 UTC+7)
        /// </summary>
        public static DateTime VietnamToday => VietnamNow.Date;

        /// <summary>
        /// Chuyển đổi một mốc thời gian bất kỳ về giờ Việt Nam (UTC+7)
        /// </summary>
        public static DateTime ToVietnamTime(this DateTime dt)
        {
            if (dt.Kind == DateTimeKind.Utc)
            {
                return TimeZoneInfo.ConvertTimeFromUtc(dt, VietnamTimeZone);
            }
            if (dt.Kind == DateTimeKind.Local)
            {
                return TimeZoneInfo.ConvertTime(dt, VietnamTimeZone);
            }
            // Unspecified: Giữ nguyên ngày giờ nếu đã biểu diễn giờ địa phương hoặc chuyển đổi
            return dt;
        }

        /// <summary>A calendar date has no time-zone offset and must not shift during JSON transport.</summary>
        public static DateTime CalendarDate(DateTime value) => DateTime.SpecifyKind(value.Date, DateTimeKind.Unspecified);

        /// <summary>For API fields explicitly defined as UTC, including SQL values returned without a Z suffix.</summary>
        public static DateTime UtcToVietnamTime(this DateTime value) =>
            (value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(value, DateTimeKind.Utc) : value).ToVietnamTime();

        /// <summary>
        /// Tính số ngày còn lại đến hạn chót theo giờ Việt Nam
        /// </summary>
        public static int GetDaysUntilDeadline(DateTime? deadline)
        {
            if (!deadline.HasValue) return int.MaxValue;
            DateTime targetDate = deadline.Value.Date;
            return (targetDate - VietnamToday).Days;
        }
    }
}
