namespace HuitJournal.Api.Services;

internal static class WorkflowMailSamples
{
    internal static string Overview(string webBaseUrl)
    {
        var today = WorkflowTools.VietnamNow.Date;
        string response = today.AddDays(7).ToString("dd/MM/yyyy"), review = today.AddDays(21).ToString("dd/MM/yyyy");
        string newer = today.AddDays(28).ToString("dd/MM/yyyy");
        string page = webBaseUrl.TrimEnd('/');
        var samples = new (string Heading, string Body)[]
        {
            ("1. Lời mời phản biện", $"Bài: Bài báo minh họa\nVòng: 1\nHạn phản hồi: {response}\nHạn đánh giá: {review}\nMở {page}/reviewer.html để nhận hoặc từ chối lời mời."),
            ("2. Gia hạn phản biện", $"Bài báo minh họa\nHạn trả lời: {response}. Hạn đánh giá: {newer}.\nLý do: Cần thêm thời gian hoàn thành nhận xét."),
            ("3. Nhắc hạn phản biện", $"Bài báo minh họa\nVòng 1. Hạn trả lời: {response}. Hạn đánh giá: {review}.\nMở {page}/reviewer.html để xử lý."),
            ("4. Kết thúc / thay người phản biện", "Tòa soạn kết thúc phân công quá hạn. Bài: Bài báo minh họa.\nLý do: Người phản biện chưa hoàn thành trong thời hạn đã thống nhất."),
            ("5. Yêu cầu sửa hoặc bổ sung bài", "Bài: Bài báo minh họa\nTòa soạn đề nghị tác giả bổ sung phương pháp nghiên cứu và hoàn chỉnh tài liệu tham khảo.\nĐây là phần nội dung Ban biên tập nhập khi yêu cầu bổ sung."),
            ("6. Thông báo quyết định bài báo", "Bài: Bài báo minh họa\nTrạng thái: Chờ chỉnh sửa\nĐề nghị tác giả sửa bài theo nhận xét phản biện và gửi bản giải trình.\nNội dung gửi tác giả lấy từ quyết định được duyệt."),
            ("7. Gửi bản in thử", "Bản in thử đang chờ xác nhận.\nTòa soạn đã gửi bản in thử. Mở hồ sơ để đọc PDF và phản hồi.\nThư thật kèm thông tin bài báo và đường dẫn mở hồ sơ."),
            ("8. Thông báo xuất bản", "Xin chào tác giả,\nBài: Bài báo minh họa\nBài báo đã được phát hành trong Số minh họa. Ngày phát hành: " + today.ToString("dd/MM/yyyy") + ".\nThư thật kèm đường dẫn đọc bài đã xuất bản."),
            ("9. Kết quả yêu cầu rút bài", "Tòa soạn thông báo kết quả xử lý yêu cầu rút Bài báo minh họa.\nThư thật dùng nguyên nội dung thông báo tác giả đã được duyệt trong hồ sơ rút bài."),
            ("10. Kết quả xử lý phản ánh", "Tòa soạn đã hoàn tất xem xét phản ánh đối với Bài báo minh họa.\nThư thật dùng nội dung thông báo tác giả trong kết quả xử lý được duyệt."),
            ("11. Thông báo đính chính / thu hồi", "Tòa soạn đã công bố thông báo cập nhật cho Bài báo minh họa.\nThư thật dùng tiêu đề và nội dung thông báo đã công bố; gửi đúng các tác giả liên quan."),
            ("12. Phản hồi liên hệ tòa soạn", "Tòa soạn đã nhận yêu cầu của anh/chị và phản hồi như sau: [nội dung trả lời do người xử lý nhập].")
        };
        return "Kính gửi anh/chị,\n\nĐây là bộ mẫu để xem các loại thư liên quan đến nghiệp vụ WF. "
            + "Tên bài, ngày và nội dung bên dưới là dữ liệu minh họa; không có bài báo hay phân công thật được tạo. "
            + "Một số thư dùng nội dung người xử lý nhập nên không có đoạn văn cố định.\n\n"
            + string.Join("\n\n────────────────────\n\n", samples.Select(s => s.Heading + "\n\n" + s.Body))
            + "\n\nThư xác nhận đăng ký và khôi phục mật khẩu thuộc phần tài khoản trên web, không nằm trong các mẫu nghiệp vụ WF trên.";
    }
}
