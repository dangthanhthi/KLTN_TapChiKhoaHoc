# Múi giờ nghiệp vụ

Các cột nghiệp vụ `NgayGui`, `NgayCapNhat`, `NgayChuyen`, `NgayPhanCong`, `NgayTaiLen` và các cột tương ứng dùng giờ Việt Nam UTC+7. API lấy giờ qua `WorkflowTools.VietnamNow`; trigger/default SQL lấy từ `SYSUTCDATETIME()` cộng 7 giờ. Không dùng giờ địa phương của hosting hoặc máy người dùng để ghi các cột này.

Các trường có hậu tố `Utc`, thời hạn token/OTP và hàng đợi email tiếp tục dùng UTC. Ngày lịch như hạn trả lời, ngày dự kiến phát hành không được tự cộng 7 giờ. Không đổi hàng loạt `DateTime` không rõ nguồn thành UTC.

Sau khi tạo/nâng cấp database từ các script cũ, chạy `Patch_VietnamTime_20261104.sql`. Script giữ nguyên tên cột, constraint và trigger; không sửa các bản ghi lịch sử. Database online đã áp dụng bản sửa có trong biên bản nghiệm thu riêng.

Với dữ liệu cũ bị trigger ghi theo giờ máy chủ: chỉ sửa khi có thời điểm UTC và lịch sử độc lập đối chiếu cùng thao tác. Không cộng 6 hoặc 7 giờ vào toàn bộ database, vì dữ liệu đúng giờ Việt Nam đang cùng tồn tại với dữ liệu cũ.
