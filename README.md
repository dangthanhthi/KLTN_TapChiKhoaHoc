# HUIT Scientific Journal Management System
### Hệ thống Quản lý Bài báo Khoa học & Xuất bản Tạp chí (Web + Windows Forms)

[![Live Web Portal](https://img.shields.io/badge/Live%20Web-Vercel-0ea5e9?style=for-the-badge)](https://kltn-tap-chi-khoa-hoc.vercel.app)
[![Backend API](https://img.shields.io/badge/REST%20API-ASP.NET%20Core%209-512bd4?style=for-the-badge)](https://huit-journal-api.runasp.net)
[![WinForms Desktop](https://img.shields.io/badge/Desktop-C%23%20WinForms%20.NET%208-0078d4?style=for-the-badge)](#project-structure--cấu-trúc-dự-án)

- **Official Live Website (Vercel):** https://kltn-tap-chi-khoa-hoc.vercel.app
- **Shared Production REST API (ASP.NET Core 9):** https://huit-journal-api.runasp.net
- **CV & Interview Quick-Reference Guide (English & Vietnamese):** [docs/CV_GUIDE_EN_VI.md](docs/CV_GUIDE_EN_VI.md)

---

## English Overview

### 1. About the Project
A full-lifecycle **Academic Journal Management & Double-Blind Peer-Review Platform** developed as a Senior Capstone Thesis (*Khóa luận Tốt nghiệp*) at **Ho Chi Minh City University of Industry and Trade (HUIT)** — Faculty of Information Technology (08/2026 – 12/2026).

The system separates public/author/reviewer workflows onto a responsive **Web Portal** and high-density editorial/governance workflows onto a **Windows Forms Desktop Application**, synchronized in real time through a single **ASP.NET Core 9 REST API** and a **21-table SQL Server** database.

### 2. System Architecture & Tech Stack
```mermaid
flowchart LR
    Web["Web Portal (HTML/CSS/JS)<br/>Vercel CDN + Rewrites<br/>Author · Reviewer · Reader"] -->|HTTPS + JWT| Api["ASP.NET Core 9 REST API<br/>EF Core 9 · RBAC · Rate Limit<br/>OutputCache · Brotli/Gzip"]
    Win["Desktop App (C# WinForms .NET 8)<br/>MVP Pattern · High-DPI PerMonitorV2<br/>Editor · Editor-in-Chief · Admin"] -->|HTTPS + JWT| Api
    Api --> Db[("SQL Server<br/>21 Tables · 7 Groups")]
    Api --> Smtp["SMTP Email Outbox<br/>Background Dispatcher"]
    Api --> Files["Protected Storage<br/>Manuscripts & Proofs"]
```

| Layer | Technologies |
|---|---|
| **Backend API** | C#, ASP.NET Core 9 (`net9.0`), Entity Framework Core 9.0.2, SQL Server |
| **Desktop Client** | C# WinForms (`net8.0-windows`, MVP architecture, `PerMonitorV2` High-DPI) |
| **Web Client** | HTML5, CSS3, Vanilla JavaScript (ES6+), responsive layout (`320px–1366px+`) |
| **Security & Auth** | JWT (`HMAC-SHA256` with `session_version` instant revocation), BCrypt (`BCrypt.Net-Next`), 6-role RBAC, IP Login Rate Limiting |
| **Deployment** | Vercel (Web static build + API rewrites), MonsterASP (ASP.NET Core API & SQL Server) |

### 3. Key Features & Engineering Highlights
1. **Strict Role Separation (6-Role RBAC & Proposal vs. Decision Boundary):**
   - **Web:** Reader (public access), Author (bilingual submission, BM-03 revision, galley proof review), Peer Reviewer (blind review evaluation).
   - **WinForms:** Editorial Board (*proposes* screening/decisions/issue preparation), Editor-in-Chief (*approves/decides* final academic outcomes & issue release), System Administrator (user/role management, ZIP/BAK backup & restore).
2. **Double-Blind Peer Review with Automated Priority Queue:**
   - Editors assign a **4-reviewer priority queue** (2 primary invited immediately + 2 standby). When a primary reviewer declines, `ReviewQueueCoordinator` promotes the next eligible standby reviewer inside the same SQL transaction and queues an SMTP invitation via `EmailOutbox`.
   - Includes **Supplemental 3rd-Reviewer Workflow** (Editor proposes → Editor-in-Chief approves → invitation sent) when two reviewers disagree.
3. **Idempotency & Optimistic Concurrency Control:**
   - **Idempotent submissions:** `SubmissionId` (`Guid`) + SHA-256 `Fingerprint` across metadata and file hashes prevent duplicate manuscripts on network retries or double-clicks.
   - **Concurrency protection:** `RowVersion` / `ExpectedRevision` checks return `HTTP 409 Conflict` if another actor updates a dossier or issue first, plus `sp_getapplock` serialization on critical transitions and backup restores.
4. **Issue Production, Pagination Check & Batch DOI Assignment:**
   - Galley proof versioning & author confirmation, automated contiguous page-range validation (`StartPage == prev.EndPage + 1`), batch DOI assignment with global duplicate detection, and optional Crossref + `doi.org` verification (`doiVerified`).
5. **Performance & Reliability:**
   - Batched workflow read endpoint (`/api/workflows/read-batch`), reducing read queries from **1,907 to 7 queries** on a 73-article dataset; `OutputCache` (60s) + Brotli/Gzip compression on JSON responses; tested locally against **10,388 articles / 2,252 accounts** and **23 E2E scenarios**.
   - Transactional **SQL Server ZIP & BAK backup/restore** with preview diffing, pre-restore safety snapshots, and automatic `RowVersion` payload synchronization.

---

## Tổng quan Tiếng Việt

### 1. Giới thiệu đề tài
Đề tài xây dựng **Hệ thống Quản lý Bài báo Khoa học & Xuất bản Tạp chí** cho **Khoa Công nghệ Thông tin – Trường Đại học Công Thương TP.HCM (HUIT)** (08/2026 – 12/2026).

Hệ thống kết hợp **Website** (cho Tác giả, Chuyên gia phản biện, Độc giả) và ứng dụng **C# Windows Forms** (cho Ban biên tập, Tổng biên tập, Quản trị viên) giao tiếp đồng bộ qua **một REST API ASP.NET Core 9 dùng chung** và **cơ sở dữ liệu SQL Server 21 bảng** (chia 7 nhóm).

### 2. Các điểm nổi bật về nghiệp vụ & kỹ thuật
- **Phân quyền RBAC 6 vai trò & tách ranh giới Đề xuất – Quyết định:** Biên tập viên kiểm tra, tổng hợp và *đề xuất*; Tổng biên tập xem căn cứ và *ra quyết định*; Quản trị viên tách biệt hoàn toàn khỏi quyền quyết định học thuật.
- **Quy trình xuất bản 6 giai đoạn chuẩn tòa soạn:** Nộp bài song ngữ → Sơ duyệt & đính kèm báo cáo kiểm tra tương đồng (Turnitin) → **Phản biện kín hai chiều** với **Priority Queue (2 chính + 2 dự phòng)** tự động đôn người thay khi từ chối & luồng **Phản biện bổ sung (chuyên gia thứ 3)** khi bất đồng → Xử lý bản sửa **BM-03** & tái phản biện → Chế bản bản in thử & tác giả xác nhận → Chuẩn bị số, kiểm tra liền mạch phân trang, cấp DOI hàng loạt & công bố.
- **Chống mất mạng / bấm đúp & chống xung đột đồng thời:** Dùng `SubmissionId` + băm SHA-256 `Fingerprint` ở bước nộp bài; dùng `RequestId` + `RowVersion` / `ExpectedRevision` (trả `HTTP 409 Conflict` khi dữ liệu đã đổi) và khóa ứng dụng SQL `sp_getapplock`.
- **Tối ưu hiệu năng & vận hành:** API đọc gộp theo lô `read-batch` (giảm **1.907 → 7 truy vấn** trên tập 73 bài), `OutputCache` 60s cho trang công khai, nén Brotli/Gzip, hàng đợi gửi email SMTP thật (`EmailOutbox`), cùng chức năng sao lưu/khôi phục toàn bộ qua **ZIP (18 bảng dữ liệu)** và **BAK SQL Server**.

---

## Project Structure · Cấu trúc dự án

```text
KLTN_TapChiKhoaHoc/
├── Web/                              # Public, Author & Reviewer Web Portal (HTML/CSS/JS -> Vercel)
├── Backend/HuitJournal.Api/          # Shared REST API (ASP.NET Core 9, EF Core 9, SQL Server)
├── Shared/                           # Shared C# policies & helpers linked by API & WinForms
├── Winform/QL_TapChi_WinForms/       # Editorial & Admin Desktop App (C# WinForms .NET 8, MVP)
│   └── Database/                     # SQL schema & migration scripts
├── scripts/                          # Clean Web build (dist/web), Vercel staging & package verification
├── tools/                            # WinForms VS2022 Designer static validator (designer_check.py)
├── docs/CV_GUIDE_EN_VI.md            # Bilingual CV & Interview Guide (English + Vietnamese)
├── SQLKLCN.sql                       # Core SQL Server database DDL & seed script
└── vercel.json                       # Vercel build & API proxy rewrite rules
```

---

## Run Locally · Hướng dẫn chạy cục bộ

### Prerequisites / Yêu cầu môi trường
- **.NET 8 SDK** (for WinForms) & **.NET 9 SDK** (for ASP.NET Core API)
- **SQL Server** (local instance)
- **Node.js 22+** (optional, for Web packaging/tests)

### 1. Database & Secrets Setup (Không lưu bí mật vào Git)
1. Create the local SQL Server database using `SQLKLCN.sql` (or `Winform/QL_TapChi_WinForms/Database/QL_TapChiKhoaHoc.sql`).
2. Configure secrets via **.NET User Secrets** or environment variables in `Backend/HuitJournal.Api` (never commit secrets):
   ```powershell
   cd Backend/HuitJournal.Api
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=QL_TapChiKhoaHoc_Test;Integrated Security=True;TrustServerCertificate=True;"
   dotnet user-secrets set "Jwt:Key" "<your-32+-byte-secret-key>"
   dotnet user-secrets set "EmailVerification:HmacSecretKey" "<your-32+-byte-hmac-key>"
   ```

### 2. Build & Run
- **Backend API (.NET 9):**
  ```powershell
  dotnet build Backend/HuitJournal.Api/HuitJournal.Api.csproj
  dotnet run --project Backend/HuitJournal.Api/HuitJournal.Api.csproj
  ```
- **WinForms Desktop App (.NET 8):**
  *(Configure target API URL in `Winform/QL_TapChi_WinForms/desktop-settings.json` or `HUIT_JOURNAL_API_URL` env var)*
  ```powershell
  dotnet build Winform/QL_TapChi_WinForms/QL_TapChi_WinForms.sln
  dotnet run --project Winform/QL_TapChi_WinForms/QL_TapChi_WinForms.csproj
  ```
- **Web Portal Build:**
  ```powershell
  node scripts/build-web.mjs
  ```

---

## Team · Nhóm thực hiện
- **Advisor / Giảng viên hướng dẫn:** ThS. Lâm Thị Họa Mi
- **Authors / Sinh viên thực hiện (HUIT – Khoa CNTT):**
  1. **Đặng Thành Thi** (`2001230918`) — Use Case & Database Design (21 tables), Author Submission Web Portal, Screening & Similarity Flow, Double-Blind Review Coordination, BM-03 Revision & Rereview, Galley Proof, Issue Preparation / Pagination / Batch DOI, Cross-Platform API Integration & Public Archive.
  2. **Trần Xuân Hướng** (`2001230339`) — Database Design, Authentication & User Management, Revision/Production Modules, System Testing & ZIP/BAK Backup/Restore.
  3. **Lưu Đức Linh** (`2001230444`) — Overall REST API Architecture, UI Wireframes/Prototypes, Auth/RBAC, Submission & Screening Support, E2E & Performance Testing.
