# Hệ thống Quản lý Studio Chụp ảnh — Aura Media Studio (C# .NET 8 WinForms)

Bản chuyển đổi chuẩn kiến trúc sang **C# (.NET 8 Windows Forms + ADO.NET `Microsoft.Data.SqlClient`)**, giữ nguyên 100% nghiệp vụ, cơ sở dữ liệu 9 bảng và tương thích trực tiếp với chuỗi băm mật khẩu `PBKDF2-HMAC-SHA256` trong `QuanLyStudio.sql`.

## Cách mở & chạy dự án
1. **Mở trên Visual Studio 2022 / 2026 (kéo thả giao diện WinForms Designer):**
   - Nháy đúp file `QuanLyStudioCS.sln`.
   - Nháy đúp `LoginForm.cs`, `MainForm.cs` hoặc 6 file trong `UI/Controls/` để mở trình kéo thả **WinForms Designer**.
   - Nhấn **`F5`** để chạy ứng dụng.
2. **Chạy bằng dòng lệnh .NET CLI:**
   ```powershell
   dotnet run
   ```
3. **Cấu hình SQL Server:**
   - Sao chép `appsettings.example.json` thành `appsettings.json` và điền mật khẩu SQL Server của máy bạn *(hoặc bấm nút **Cấu hình DB** ngay trên màn hình Đăng nhập)*.
   - Tài khoản mẫu: `ql_studio` / `tv_minhanh` / `photo_duy` / `kt_linh` — Mật khẩu: `Studio@123`.
