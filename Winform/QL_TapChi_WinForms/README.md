# KLCN WinForms

Bản làm việc mới của ứng dụng quản lý bài báo tạp chí khoa học, tách từ project được người dùng chỉ định tại Desktop/Khoa Luan Cu Nhan/QL_TapChi_WinForms ngày 20/10/2026. Source cũ giữ nguyên. Bản mới đã được đối chiếu hash 195 file tại thời điểm sao chép; xem docs/BASELINE_SOURCE.json.

## Mở và chạy

Mở QL_TapChi_WinForms.sln ngay trong thư mục này bằng Visual Studio 2022 có .NET desktop development và .NET 8 SDK. Chọn project QL_TapChi_WinForms làm startup project rồi F5. Từ terminal có thể chạy:

```powershell
dotnet build QL_TapChi_WinForms.sln -c Debug
dotnet run --project QL_TapChi_WinForms.csproj
```

Đăng nhập dùng tài khoản hiện có trên API. Cấu hình API công khai nằm trong desktop-settings.json, có thể bị ghi đè bởi biến môi trường HUIT_JOURNAL_API_URL. Vercel phục vụ giao diện web; API WinForms là https://huit-journal-api.runasp.net. Dữ liệu vận hành nằm phía server, không sao chép cơ sở dữ liệu cloud về máy.

Không đưa theo cache bin/obj/.vs cũ, bản sao lưu, script chỉnh giao diện cũ, báo cáo audit cũ hoặc thư mục tải lên tích lũy. bin/obj được tạo mới khi build. Database/ chứa SQL tham khảo từ source, không tự chạy các script này vào database đang vận hành.

## Chia việc

Anti phụ trách UI/Views, UI/Forms, UI/Components, UI/Styles, Designer và bố cục ba vai trò. Đọc PROMPT_ANTI_FRONTEND.md và docs/KE_HOACH_HOAN_THIEN_3_VAI_TRO_WINFORMS.md.

Codex phụ trách Data, Models, Services, phân quyền và hợp đồng gọi API. Hợp đồng giao diện với service nằm ở docs/HOP_DONG_FRONTEND_BACKEND.md.

## Thay đổi service đã thực hiện

AuthService.CurrentWorkRole xác minh phiên đăng nhập, vai trò được cấp và chế độ đang sử dụng. Admin không mang quyền Editor/EIC vào chế độ Admin. BTV được điều phối phản biện thông thường; quyết định cuối và phản biện thứ ba vẫn theo các guard EIC riêng.

IssueWorkflowPolicy cung cấp quyền chuẩn bị, sửa nháp, gửi duyệt, trả lại và phát hành theo vai trò/trạng thái. SoTapChiService.GetPermissions là điểm để UI lấy quyền. Service lưu nháp áp dụng lại quyền dựa trên dữ liệu đọc mới. Kiểm tra phát hành từ chối số chưa được trình duyệt.

Xếp bài, gỡ bài và sửa trang/DOI áp dụng cùng policy trên số đọc mới. Chuyển bài kiểm tra cả số nguồn và số đích. Không sửa số chờ duyệt/đã xuất bản bằng quyền EIC; BTV sửa số nháp hoặc số được trả lại. Kiểm tra trùng trang chặn lưu khi không tải được dữ liệu.

Các thay đổi trên chưa hoàn thành luồng API gửi duyệt/trả lại. Hạn chế đang biết: TrinhDuyetSoBao cũ gọi lưu nháp để đổi trạng thái nên bị chặn; cần action server riêng. Bản in thử còn suy diễn phản hồi từ trạng thái bài. Giao diện đang do Anti cập nhật theo policy mới. Không coi bản build hiện tại là đã nghiệm thu toàn bộ ba vai trò.

## Kiểm tra

```powershell
dotnet run --project tests/RolePolicyTests/RolePolicyTests.csproj -c Debug
```

Lượt hiện tại đạt 320 assertions. HTTP trong kiểm tra được chặn bởi handler cục bộ; không đăng nhập, ghi dữ liệu hoặc gửi email tới API cloud. Đây là kiểm tra phân quyền và một số guard service, không thay thế kiểm thử API thật và giao diện.

## Source API tìm thấy

docs/reference-api/API_THAM_KHAO_20261019.zip chứa sáu file C# và một diff trong gói Downloads/WinForms_LienKet_20261019. Đây là một phần source tham khảo, thiếu project/DbContext/models và không đủ build server.

Có một project JMS.API khác trong Documents/antigravity/brave-hertz; controller số báo trả dữ liệu placeholder và route không tương ứng API hiện tại, nên không dùng làm backend đang triển khai. Chưa tìm thấy đủ source server huit-journal-api.runasp.net trong các thư mục dự án đã tìm trên ổ C. Source đang deploy cần nhóm trưởng cung cấp.
