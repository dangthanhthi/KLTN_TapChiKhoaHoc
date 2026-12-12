# CV & Technical Interview Guide (English & Vietnamese)
### Tài liệu hướng dẫn viết CV & Trả lời phỏng vấn — Dự án HUIT Journal

- **Live Website (Vercel):** https://kltn-tap-chi-khoa-hoc.vercel.app
- **GitHub Repository:** https://github.com/dangthanhthi/KLTN_TapChiKhoaHoc
- **Production REST API:** https://huit-journal-api.runasp.net
- **Role / Vai trò:** Full-Stack Developer (ASP.NET Core Backend, C# WinForms & Web)

---

## PART 1: READY-TO-COPY CV CONTENT (ENGLISH)

### Option A — Compact Version (3 Bullets, Best for 1-Page CV)
> **Academic Journal Management & Peer-Review Platform (Web + Desktop)** | *Full-Stack .NET Developer (Team of 3)*  
> *08/2026 – 12/2026 · Live: https://kltn-tap-chi-khoa-hoc.vercel.app · Code: https://github.com/dangthanhthi/KLTN_TapChiKhoaHoc*  
> *Tech Stack: ASP.NET Core 9, C# WinForms (.NET 8, MVP), EF Core 9, SQL Server, HTML5/CSS3/JS, JWT, Vercel*
> - Architected a cross-platform journal workflow connecting a **responsive Web portal** (Author, Reviewer, Reader) and a **WinForms desktop client** (Editorial Board, Editor-in-Chief, Admin) via a shared **ASP.NET Core 9 REST API** and **21-table SQL Server** database with **6-role RBAC**.
> - Implemented end-to-end manuscript processing modules: bilingual submission, double-blind peer review with an automated **4-reviewer Priority Queue** & supplemental 3rd-reviewer approval flow, BM-03 revision tracking, galley proof approval, and contiguous pagination / batch DOI validation.
> - Engineered **idempotent submissions** (`SubmissionId` + SHA-256 `Fingerprint`) and **optimistic concurrency control** (`RowVersion` / `ExpectedRevision` returning HTTP `409 Conflict`), while cutting API read queries from **1,907 to 7 batch calls** on a 73-article dataset.

### Option B — Detailed Version (5 Bullets, Best for Backend / Full-Stack .NET Roles)
> **Academic Journal Management & Peer-Review Platform** | *Full-Stack .NET Developer (Team of 3)*  
> *Live Demo: https://kltn-tap-chi-khoa-hoc.vercel.app · GitHub: https://github.com/dangthanhthi/KLTN_TapChiKhoaHoc*
> - Designed the business workflow (`NV01–NV06`, `UC01–UC15`) and a **21-table relational SQL Server schema** (7 logical groups) with **6-role RBAC** separating editorial proposals from Editor-in-Chief academic decisions.
> - Built the author submission Web portal and WinForms MVP editorial workflows covering screening + similarity report attachment, double-blind peer review (`2 primary + 2 standby` priority queue with automatic transactional promotion on decline), BM-03 revision reconciliation, and rereview rounds.
> - Developed galley proof production, issue preparation, contiguous page-range checking (`StartPage == prev.EndPage + 1`), batch DOI assignment with uniqueness enforcement, Crossref/doi.org verification integration, and public archive publishing.
> - Prevented duplicate writes and stale concurrent edits using `SubmissionId` + SHA-256 request fingerprinting, `RequestId` command receipts, `RowVersion`/`ExpectedRevision` (`409 Conflict`), and SQL `sp_getapplock`.
> - Optimized data access via `/api/workflows/read-batch` (**1,907 → 7 queries** across 73 articles), `OutputCache` (60s), and Brotli/Gzip compression; validated locally against **10,388 articles / 2,252 accounts** (~102 ms avg for public archive API) and **23 E2E test scenarios**.

---

## PHẦN 2: NỘI DUNG VIẾT CV (TIẾNG VIỆT)

### Mẫu ngắn gọn (khuyên dùng cho CV 1 trang)
> **Hệ thống Quản lý Bài báo Khoa học & Xuất bản Tạp chí (Web + Windows Forms)** | *Lập trình viên Full-Stack .NET (Nhóm 3 người)*  
> *08/2026 – 12/2026 · Web: https://kltn-tap-chi-khoa-hoc.vercel.app · GitHub: https://github.com/dangthanhthi/KLTN_TapChiKhoaHoc*  
> *Công nghệ: ASP.NET Core 9, C# WinForms (.NET 8, MVP), EF Core 9, SQL Server, HTML/CSS/JS, JWT, BCrypt, SMTP*
> - Thiết kế CSDL **21 bảng** (SQL Server) và xây dựng kiến trúc **Web + WinForms MVP** kết nối đồng bộ qua **REST API ASP.NET Core 9 dùng chung** với phân quyền **RBAC 6 vai trò** (tách ranh giới Đề xuất – Quyết định).
> - Phát triển quy trình xuất bản khép kín: nộp bài song ngữ, sơ duyệt & báo cáo tương đồng, **phản biện kín hai chiều** qua **Priority Queue** tự động mời dự phòng & luồng mời chuyên gia thứ 3 khi bất đồng, xử lý bản sửa **BM-03**, chế bản bản in thử, kiểm tra phân trang liền mạch và cấp DOI hàng loạt.
> - Cài đặt cơ chế chống nộp trùng khi mất mạng (**Idempotency** với `SubmissionId` + SHA-256) và chống ghi đè đồng thời (`RowVersion` / `ExpectedRevision` trả `409 Conflict`); tối ưu đọc gộp theo lô giảm **1.907 → 7 truy vấn** (trên 73 bài) và kiểm thử trên tập **10.388 bài báo / 2.252 tài khoản**.

---

## PART 3: INTERVIEW CHEAT SHEET (ENGLISH & VIETNAMESE)

### Q1. How do Web and WinForms stay synchronized without calling each other directly?
*Làm sao Web và WinForms đồng bộ dữ liệu mà không gọi trực tiếp sang nhau?*
- **EN:** Both Web (`fetch` via Vercel `/api` rewrite) and WinForms (`.NET HttpClient` targeting `ApiBaseUrl`) act as clients to a single **ASP.NET Core 9 REST API** backed by one shared **SQL Server** and protected file storage. Authentication uses stateless **JWT (`HMAC-SHA256`)** with a `session_version` claim verified in `OnTokenValidated` against `AuthVersion` in the DB so tokens can be revoked immediately on password reset, logout, or account lock.
- **VI:** Cả Web và WinForms đều là Client gọi chung một REST API qua HTTPS và dùng chung SQL Server + kho file. Xác thực dùng JWT ký `HMAC-SHA256` kèm claim `session_version` đối chiếu với `AuthVersion` trong DB ở mỗi request bảo vệ để thu hồi token tức thì khi đổi mật khẩu hoặc khóa tài khoản.

### Q2. How do you prevent duplicate submissions on network drops or double-clicks?
*Xử lý thế nào nếu người dùng bấm nộp bài hai lần hoặc rớt mạng giữa chừng?*
- **EN:** The submission endpoint (`BaiBaoSubmission.cs`) receives a client `SubmissionId` (`Guid`), acquires a SQL transaction lock on `Journal:Submission:{SubmissionId}`, and computes a SHA-256 `Fingerprint` covering metadata, authors, and file SHA-256 hashes. Retries with matching `SubmissionId` + `Fingerprint` return the existing article without creating duplicates; reusing the same `SubmissionId` for different data is rejected. WinForms editorial actions follow the same pattern using `RequestId` command receipts.
- **VI:** API nhận `SubmissionId` (`Guid`), khóa logic trong transaction SQL và tính mã băm SHA-256 `Fingerprint` từ metadata + hash từng file. Gửi lại đúng cặp này sẽ trả về hồ sơ đã tạo trước đó; còn cố dùng lại mã cũ cho nội dung khác sẽ bị từ chối. Các thao tác WinForms dùng chung cơ chế `RequestId`.

### Q3. How do you handle two editors modifying the same dossier or issue at the same time?
*Nếu hai cán bộ cùng mở và lưu một hồ sơ hoặc số tạp chí thì xử lý ra sao?*
- **EN:** Every mutating workflow command sends `ExpectedRevision` derived from live entity state and SQL Server `RowVersion`. If another user saves changes first, the revision mismatches and the API rejects the stale command with `HTTP 409 Conflict`, prompting the client to reload the latest dossier before acting.
- **VI:** Mọi thao tác ghi đều gửi kèm `ExpectedRevision` (gắn với `RowVersion`). Nếu có người lưu trước làm thay đổi dữ liệu, lệnh gửi sau bị API từ chối với mã `409 Conflict` và yêu cầu tải lại hồ sơ mới nhất.

### Q4. How does the automated Priority Queue for double-blind peer review work?
*Hàng đợi ưu tiên phản biện hoạt động thế nào khi chuyên gia từ chối hoặc bất đồng?*
- **EN:** Editors configure a 4-reviewer priority queue (`1–2` primary invited immediately, `3–4` queued). Inside the exact transaction where a primary reviewer declines, `ReviewQueueCoordinator.Advance` checks active slots (`< 2`), validates specialization/no COI on the next queued reviewer, promotes them to pending, raises an in-app notification, and queues an SMTP email via `EmailOutbox`. If two submitted reports conflict, a separate **Supplemental Review** flow requires Editor-in-Chief approval before inviting a 3rd reviewer.
- **VI:** BTV chọn 4 chuyên gia (1–2 mời ngay, 3–4 nằm chờ trong hàng đợi). Ngay trong transaction lúc chuyên gia chính bấm từ chối, `ReviewQueueCoordinator.Advance` đếm suất còn hiệu lực (`< 2`), kiểm tra chuyên môn/không xung đột lợi ích, tự đôn người dự phòng tiếp theo lên mời ngay và đẩy mail vào `EmailOutbox`. Nếu 2 phiếu bất đồng, quy trình **Phản biện bổ sung** yêu cầu TBT duyệt trước khi mời người thứ 3.

### Q5. What are the known trade-offs and how would you scale this in production?
*Hạn chế hiện tại là gì và nếu đưa lên hệ thống thực tế lớn hơn em sẽ nâng cấp gì?*
- **EN:** (1) Assign articles to individual managing editors rather than a shared role queue; (2) Move manuscript files from local server disk (`Uploads/`) to object storage (S3 / Azure Blob) with scheduled automated backups; (3) Replace manual Turnitin report entry and simulated DOIs with official Turnitin/Crossref deposit APIs; (4) Run multi-user load testing directly against the production hosting environment.
- **VI:** (1) Giao việc đích danh cho từng BTV thay vì hộp việc chung theo vai trò; (2) Chuyển kho file PDF từ đĩa máy chủ sang Object Storage (S3/Azure Blob) có lịch backup đồng bộ; (3) Tích hợp API nộp/kiểm tra Crossref & Turnitin chính thức thay cho quy trình mô phỏng/nhập tay; (4) Đo tải đồng thời trực tiếp trên hạ tầng production.
