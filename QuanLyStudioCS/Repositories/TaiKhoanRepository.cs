using Microsoft.Data.SqlClient;
using QuanLyStudioCS.Database;
using QuanLyStudioCS.Models;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.Repositories;

public class TaiKhoanRepository
{
    private readonly AuditLogRepository _auditLog = new();

    public TaiKhoan? DangNhap(string? tenDangNhap, string? rawPassword)
    {
        if (ValidationUtil.IsBlank(tenDangNhap) || ValidationUtil.IsBlank(rawPassword))
            throw new ArgumentException("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");

        string cleanUser = tenDangNhap!.Trim();
        if (!DbConnection.IsDemoMode)
        {
            const string sql = """
                SELECT tk.MaTK, tk.MaNV, nv.HoTen, tk.TenDangNhap, tk.MatKhauHash, tk.VaiTro, tk.TrangThai
                FROM tbl_TaiKhoan tk
                INNER JOIN tbl_NhanVien nv ON tk.MaNV = nv.MaNV
                WHERE tk.TenDangNhap = @u
                """;
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u", cleanUser);
                using var r = cmd.ExecuteReader();
                if (!r.Read())
                    return null;

                string trangThai = r.GetString(6);
                string storedHash = r.GetString(4);
                if (!string.Equals("Hoạt động", trangThai, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Tài khoản đã bị khóa hoặc ngừng hoạt động. Vui lòng liên hệ QL Studio.");
                if (!PasswordUtil.Matches(rawPassword, storedHash))
                    return null;

                var tk = new TaiKhoan(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), storedHash, r.GetString(5), trangThai);
                r.Close();
                _auditLog.GhiLog(tk.TenDangNhap, "Đăng nhập", "Đăng nhập hệ thống thành công (SQL Server)");
                return tk;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "đăng nhập hệ thống");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var tk = DemoDataStore.TaiKhoans.FirstOrDefault(x => string.Equals(x.TenDangNhap, cleanUser, StringComparison.OrdinalIgnoreCase));
            if (tk is null)
                return null;
            if (!string.Equals("Hoạt động", tk.TrangThai, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Tài khoản đã bị khóa hoặc ngừng hoạt động. Vui lòng liên hệ QL Studio.");
            if (!PasswordUtil.Matches(rawPassword, tk.MatKhauHash))
                return null;

            _auditLog.GhiLog(tk.TenDangNhap, "Đăng nhập", "Đăng nhập hệ thống thành công (Chế độ Demo)");
            return tk;
        }
    }

    public List<TaiKhoan> GetAll()
    {
        SessionManager.RequireRole("QL Studio");
        if (!DbConnection.IsDemoMode)
        {
            const string sql = """
                SELECT tk.MaTK, tk.MaNV, nv.HoTen, tk.TenDangNhap, tk.MatKhauHash, tk.VaiTro, tk.TrangThai
                FROM tbl_TaiKhoan tk
                INNER JOIN tbl_NhanVien nv ON tk.MaNV = nv.MaNV
                ORDER BY tk.MaTK
                """;
            var list = new List<TaiKhoan>();
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new TaiKhoan(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.GetString(5), r.GetString(6)));
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "tải danh sách tài khoản");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            foreach (var tk in DemoDataStore.TaiKhoans)
                tk.HoTenNV = DemoDataStore.FindTenNhanVien(tk.MaNV);
            return [.. DemoDataStore.TaiKhoans];
        }
    }

    public bool ExistsByUsername(string tenDangNhap, string? excludeMaTK = null)
    {
        string clean = tenDangNhap.Trim();
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT COUNT(1) FROM tbl_TaiKhoan WHERE TenDangNhap = @u AND (@ex IS NULL OR MaTK <> @ex)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u", clean);
                cmd.Parameters.AddWithValue("@ex", (object?)excludeMaTK ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "kiểm tra trùng tên đăng nhập");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return DemoDataStore.TaiKhoans.Any(tk =>
                string.Equals(tk.TenDangNhap, clean, StringComparison.OrdinalIgnoreCase)
                && (excludeMaTK is null || !string.Equals(tk.MaTK, excludeMaTK, StringComparison.OrdinalIgnoreCase)));
        }
    }

    public void ValidateNewAccount(TaiKhoan tk, string? rawPassword)
    {
        if (ValidationUtil.IsBlank(tk.MaTK) || ValidationUtil.IsBlank(tk.MaNV)
            || ValidationUtil.IsBlank(tk.TenDangNhap) || ValidationUtil.IsBlank(tk.VaiTro))
        {
            throw new ArgumentException("Vui lòng nhập đầy đủ Mã TK, Nhân viên, Tên đăng nhập và Vai trò.");
        }
        if (!PasswordUtil.IsStrongPassword(rawPassword))
            throw new ArgumentException(PasswordUtil.StrengthRuleMessage);
        if (ExistsByUsername(tk.TenDangNhap))
            throw new InvalidOperationException($"Tên đăng nhập '{tk.TenDangNhap}' đã tồn tại trong hệ thống.");
    }

    public void TaoTaiKhoan(TaiKhoan tk, string? rawPassword)
    {
        SessionManager.RequireRole("QL Studio");
        ValidateNewAccount(tk, rawPassword);
        string hash = PasswordUtil.HashPassword(rawPassword);
        string trangThai = ValidationUtil.IsBlank(tk.TrangThai) ? "Hoạt động" : tk.TrangThai;

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "INSERT INTO tbl_TaiKhoan (MaTK, MaNV, TenDangNhap, MatKhauHash, VaiTro, TrangThai) VALUES (@id, @nv, @u, @h, @vt, @tt)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", tk.MaTK.Trim());
                cmd.Parameters.AddWithValue("@nv", tk.MaNV.Trim());
                cmd.Parameters.AddWithValue("@u", tk.TenDangNhap.Trim());
                cmd.Parameters.AddWithValue("@h", hash);
                cmd.Parameters.AddWithValue("@vt", tk.VaiTro.Trim());
                cmd.Parameters.AddWithValue("@tt", trangThai);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Tạo tài khoản", $"Tạo tài khoản {tk.TenDangNhap} (Vai trò: {tk.VaiTro})");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "tạo tài khoản mới");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            if (DemoDataStore.TaiKhoans.Any(x => string.Equals(x.MaTK, tk.MaTK.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Mã tài khoản '{tk.MaTK}' đã tồn tại.");

            DemoDataStore.TaiKhoans.Add(new TaiKhoan(
                tk.MaTK.Trim(), tk.MaNV.Trim(), DemoDataStore.FindTenNhanVien(tk.MaNV.Trim()),
                tk.TenDangNhap.Trim(), hash, tk.VaiTro.Trim(), trangThai));
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Tạo tài khoản", $"Tạo tài khoản {tk.TenDangNhap} (Vai trò: {tk.VaiTro})");
    }

    public void CapNhatTaiKhoan(string maTK, string vaiTroMoi, string trangThaiMoi)
    {
        SessionManager.RequireRole("QL Studio");
        if (ValidationUtil.IsBlank(vaiTroMoi) || ValidationUtil.IsBlank(trangThaiMoi))
            throw new ArgumentException("Vai trò và trạng thái không được để trống.");
        if (SessionManager.CurrentUser is not null
            && string.Equals(SessionManager.CurrentUser.MaTK, maTK, StringComparison.OrdinalIgnoreCase)
            && !string.Equals("Hoạt động", trangThaiMoi, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Không thể tự khóa tài khoản đang đăng nhập.");
        }

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "UPDATE tbl_TaiKhoan SET VaiTro = @vt, TrangThai = @tt WHERE MaTK = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@vt", vaiTroMoi);
                cmd.Parameters.AddWithValue("@tt", trangThaiMoi);
                cmd.Parameters.AddWithValue("@id", maTK);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Cập nhật tài khoản", $"Cập nhật mã TK {maTK} ({vaiTroMoi}, {trangThaiMoi})");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "cập nhật tài khoản");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var tk = DemoDataStore.TaiKhoans.FirstOrDefault(x => string.Equals(x.MaTK, maTK, StringComparison.OrdinalIgnoreCase));
            if (tk is not null)
            {
                tk.VaiTro = vaiTroMoi;
                tk.TrangThai = trangThaiMoi;
            }
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Cập nhật tài khoản", $"Cập nhật mã TK {maTK} ({vaiTroMoi}, {trangThaiMoi})");
    }

    public void CapNhatTrangThai(string maTK, string trangThaiMoi)
    {
        SessionManager.RequireRole("QL Studio");
        if (SessionManager.CurrentUser is not null
            && string.Equals(SessionManager.CurrentUser.MaTK, maTK, StringComparison.OrdinalIgnoreCase)
            && !string.Equals("Hoạt động", trangThaiMoi, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Không thể tự khóa tài khoản đang đăng nhập.");
        }

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "UPDATE tbl_TaiKhoan SET TrangThai = @tt WHERE MaTK = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tt", trangThaiMoi);
                cmd.Parameters.AddWithValue("@id", maTK);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Cập nhật trạng thái TK", $"Đổi trạng thái mã TK {maTK} -> {trangThaiMoi}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "đổi trạng thái tài khoản");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var tk = DemoDataStore.TaiKhoans.FirstOrDefault(x => string.Equals(x.MaTK, maTK, StringComparison.OrdinalIgnoreCase));
            if (tk is not null) tk.TrangThai = trangThaiMoi;
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Cập nhật trạng thái TK", $"Đổi trạng thái mã TK {maTK} -> {trangThaiMoi}");
    }

    public void CapNhatVaiTro(string maTK, string vaiTroMoi)
    {
        SessionManager.RequireRole("QL Studio");
        if (ValidationUtil.IsBlank(vaiTroMoi))
            throw new ArgumentException("Vai trò không được để trống.");

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "UPDATE tbl_TaiKhoan SET VaiTro = @vt WHERE MaTK = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@vt", vaiTroMoi);
                cmd.Parameters.AddWithValue("@id", maTK);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Phân quyền RBAC", $"Cập nhật vai trò mã TK {maTK} -> {vaiTroMoi}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "phân quyền tài khoản");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var tk = DemoDataStore.TaiKhoans.FirstOrDefault(x => string.Equals(x.MaTK, maTK, StringComparison.OrdinalIgnoreCase));
            if (tk is not null) tk.VaiTro = vaiTroMoi;
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Phân quyền RBAC", $"Cập nhật vai trò mã TK {maTK} -> {vaiTroMoi}");
    }

    public void DatLaiMatKhau(string maTK, string? newRawPassword)
    {
        SessionManager.RequireRole("QL Studio");
        if (!PasswordUtil.IsStrongPassword(newRawPassword))
            throw new ArgumentException(PasswordUtil.StrengthRuleMessage);

        string newHash = PasswordUtil.HashPassword(newRawPassword);
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "UPDATE tbl_TaiKhoan SET MatKhauHash = @h WHERE MaTK = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@h", newHash);
                cmd.Parameters.AddWithValue("@id", maTK);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Đặt lại mật khẩu", $"Đặt lại mật khẩu cho mã TK {maTK}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "đặt lại mật khẩu");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var tk = DemoDataStore.TaiKhoans.FirstOrDefault(x => string.Equals(x.MaTK, maTK, StringComparison.OrdinalIgnoreCase));
            if (tk is not null) tk.MatKhauHash = newHash;
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Đặt lại mật khẩu", $"Đặt lại mật khẩu cho mã TK {maTK}");
    }
}
