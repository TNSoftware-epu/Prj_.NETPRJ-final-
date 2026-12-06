using Microsoft.Data.SqlClient;
using QuanLyStudioCS.Database;
using QuanLyStudioCS.Models;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.Repositories;

public class NhanVienRepository
{
    private readonly AuditLogRepository _auditLog = new();

    public List<NhanVien> GetAll()
    {
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT MaNV, HoTen, CCCD, ChucVu, SDT, NgayCong, TrangThai FROM tbl_NhanVien ORDER BY MaNV";
            var list = new List<NhanVien>();
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new NhanVien(
                        r.GetString(0), r.GetString(1), r.GetString(2),
                        r.GetString(3), r.GetString(4), r.GetInt32(5), r.GetString(6)));
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "tải danh sách nhân viên");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return [.. DemoDataStore.NhanViens];
        }
    }

    public bool ExistsByCccd(string cccd, string? excludeMaNV = null)
    {
        if (ValidationUtil.IsBlank(cccd)) return false;
        string clean = cccd.Trim();
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT COUNT(1) FROM tbl_NhanVien WHERE CCCD = @c AND (@ex IS NULL OR MaNV <> @ex)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@c", clean);
                cmd.Parameters.AddWithValue("@ex", (object?)excludeMaNV ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "kiểm tra trùng CCCD");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return DemoDataStore.NhanViens.Any(nv =>
                string.Equals(nv.Cccd, clean, StringComparison.Ordinal)
                && (excludeMaNV is null || !string.Equals(nv.MaNV, excludeMaNV, StringComparison.OrdinalIgnoreCase)));
        }
    }

    public bool ExistsBySdt(string sdt, string? excludeMaNV = null)
    {
        string clean = sdt.Trim();
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT COUNT(1) FROM tbl_NhanVien WHERE SDT = @s AND (@ex IS NULL OR MaNV <> @ex)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@s", clean);
                cmd.Parameters.AddWithValue("@ex", (object?)excludeMaNV ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "kiểm tra trùng SĐT nhân viên");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return DemoDataStore.NhanViens.Any(nv =>
                string.Equals(nv.Sdt, clean, StringComparison.Ordinal)
                && (excludeMaNV is null || !string.Equals(nv.MaNV, excludeMaNV, StringComparison.OrdinalIgnoreCase)));
        }
    }

    public void Insert(NhanVien nv)
    {
        SessionManager.RequireRole("QL Studio");
        ValidateNhanVien(nv, null);

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "INSERT INTO tbl_NhanVien (MaNV, HoTen, CCCD, ChucVu, SDT, NgayCong, TrangThai) VALUES (@id, @ten, @cccd, @cv, @sdt, @cong, @tt)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", nv.MaNV.Trim());
                cmd.Parameters.AddWithValue("@ten", nv.HoTen.Trim());
                cmd.Parameters.AddWithValue("@cccd", nv.Cccd.Trim());
                cmd.Parameters.AddWithValue("@cv", nv.ChucVu.Trim());
                cmd.Parameters.AddWithValue("@sdt", nv.Sdt.Trim());
                cmd.Parameters.AddWithValue("@cong", nv.NgayCong);
                cmd.Parameters.AddWithValue("@tt", nv.TrangThai);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Thêm nhân viên", $"Thêm nhân viên {nv.MaNV} - {nv.HoTen}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "thêm nhân viên");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            if (DemoDataStore.NhanViens.Any(x => string.Equals(x.MaNV, nv.MaNV.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Mã nhân viên '{nv.MaNV}' đã tồn tại.");
            DemoDataStore.NhanViens.Add(nv);
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Thêm nhân viên", $"Thêm nhân viên {nv.MaNV} - {nv.HoTen}");
    }

    public void InsertWithAccount(NhanVien nv, TaiKhoan tk, string? rawPassword)
    {
        SessionManager.RequireRole("QL Studio");
        ValidateNhanVien(nv, null);
        new TaiKhoanRepository().ValidateNewAccount(tk, rawPassword);
        string hash = PasswordUtil.HashPassword(rawPassword);
        string trangThaiTK = ValidationUtil.IsBlank(tk.TrangThai) ? "Hoạt động" : tk.TrangThai;

        if (!DbConnection.IsDemoMode)
        {
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var tx = conn.BeginTransaction();
                try
                {
                    const string sqlNV = "INSERT INTO tbl_NhanVien (MaNV, HoTen, CCCD, ChucVu, SDT, NgayCong, TrangThai) VALUES (@id, @ten, @cccd, @cv, @sdt, @cong, @tt)";
                    using (var cmd = new SqlCommand(sqlNV, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@id", nv.MaNV.Trim());
                        cmd.Parameters.AddWithValue("@ten", nv.HoTen.Trim());
                        cmd.Parameters.AddWithValue("@cccd", nv.Cccd.Trim());
                        cmd.Parameters.AddWithValue("@cv", nv.ChucVu.Trim());
                        cmd.Parameters.AddWithValue("@sdt", nv.Sdt.Trim());
                        cmd.Parameters.AddWithValue("@cong", nv.NgayCong);
                        cmd.Parameters.AddWithValue("@tt", nv.TrangThai);
                        cmd.ExecuteNonQuery();
                    }

                    const string sqlTK = "INSERT INTO tbl_TaiKhoan (MaTK, MaNV, TenDangNhap, MatKhauHash, VaiTro, TrangThai) VALUES (@tk, @nv, @u, @h, @vt, @tt)";
                    using (var cmd = new SqlCommand(sqlTK, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@tk", tk.MaTK.Trim());
                        cmd.Parameters.AddWithValue("@nv", nv.MaNV.Trim());
                        cmd.Parameters.AddWithValue("@u", tk.TenDangNhap.Trim());
                        cmd.Parameters.AddWithValue("@h", hash);
                        cmd.Parameters.AddWithValue("@vt", tk.VaiTro.Trim());
                        cmd.Parameters.AddWithValue("@tt", trangThaiTK);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    _auditLog.GhiLog(SessionManager.CurrentUsername, "Thêm nhân viên kèm TK", $"Thêm NV {nv.MaNV} và TK {tk.TenDangNhap}");
                    return;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "thêm nhân viên kèm tài khoản");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            if (DemoDataStore.NhanViens.Any(x => string.Equals(x.MaNV, nv.MaNV.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Mã nhân viên '{nv.MaNV}' đã tồn tại.");
            if (DemoDataStore.TaiKhoans.Any(x => string.Equals(x.MaTK, tk.MaTK.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Mã tài khoản '{tk.MaTK}' đã tồn tại.");

            DemoDataStore.NhanViens.Add(nv);
            DemoDataStore.TaiKhoans.Add(new TaiKhoan(
                tk.MaTK.Trim(), nv.MaNV.Trim(), nv.HoTen.Trim(),
                tk.TenDangNhap.Trim(), hash, tk.VaiTro.Trim(), trangThaiTK));
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Thêm nhân viên kèm TK", $"Thêm NV {nv.MaNV} và TK {tk.TenDangNhap}");
    }

    public void Update(NhanVien nv)
    {
        SessionManager.RequireRole("QL Studio");
        ValidateNhanVien(nv, nv.MaNV);

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "UPDATE tbl_NhanVien SET HoTen = @ten, CCCD = @cccd, ChucVu = @cv, SDT = @sdt, NgayCong = @cong, TrangThai = @tt WHERE MaNV = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ten", nv.HoTen.Trim());
                cmd.Parameters.AddWithValue("@cccd", nv.Cccd.Trim());
                cmd.Parameters.AddWithValue("@cv", nv.ChucVu.Trim());
                cmd.Parameters.AddWithValue("@sdt", nv.Sdt.Trim());
                cmd.Parameters.AddWithValue("@cong", nv.NgayCong);
                cmd.Parameters.AddWithValue("@tt", nv.TrangThai);
                cmd.Parameters.AddWithValue("@id", nv.MaNV.Trim());
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Cập nhật nhân viên", $"Cập nhật nhân viên {nv.MaNV} - {nv.HoTen}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "cập nhật nhân viên");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var existing = DemoDataStore.NhanViens.FirstOrDefault(x => string.Equals(x.MaNV, nv.MaNV, StringComparison.OrdinalIgnoreCase));
            if (existing is not null)
            {
                existing.CapNhatThongTin(nv.HoTen.Trim(), nv.Sdt.Trim());
                existing.Cccd = nv.Cccd.Trim();
                existing.ChucVu = nv.ChucVu.Trim();
                existing.NgayCong = nv.NgayCong;
                existing.TrangThai = nv.TrangThai;
            }
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Cập nhật nhân viên", $"Cập nhật nhân viên {nv.MaNV} - {nv.HoTen}");
    }

    public void Delete(string maNV)
    {
        SessionManager.RequireRole("QL Studio");
        if (SessionManager.CurrentUser is not null
            && string.Equals(SessionManager.CurrentUser.MaNV, maNV, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Không thể xóa hồ sơ của nhân viên đang đăng nhập.");
        }
        if (HasRelatedSchedule(maNV))
        {
            throw new InvalidOperationException($"Nhân viên '{maNV}' đang được phân công trong Lịch làm việc. Vui lòng xóa lịch làm trước hoặc chuyển trạng thái sang 'Đã nghỉ việc'.");
        }

        if (!DbConnection.IsDemoMode)
        {
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var tx = conn.BeginTransaction();
                try
                {
                    string[] sqls =
                    [
                        "DELETE FROM tbl_TaiKhoan WHERE MaNV = @id",
                        "DELETE FROM tbl_BienBan WHERE MaNV = @id",
                        "DELETE FROM tbl_NhanVien WHERE MaNV = @id"
                    ];
                    foreach (string s in sqls)
                    {
                        using var cmd = new SqlCommand(s, conn, tx);
                        cmd.Parameters.AddWithValue("@id", maNV);
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                    _auditLog.GhiLog(SessionManager.CurrentUsername, "Xóa nhân viên", $"Xóa nhân viên mã {maNV}");
                    return;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "xóa nhân viên");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            DemoDataStore.TaiKhoans.RemoveAll(t => string.Equals(t.MaNV, maNV, StringComparison.OrdinalIgnoreCase));
            DemoDataStore.BienBans.RemoveAll(b => string.Equals(b.MaNV, maNV, StringComparison.OrdinalIgnoreCase));
            DemoDataStore.NhanViens.RemoveAll(n => string.Equals(n.MaNV, maNV, StringComparison.OrdinalIgnoreCase));
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Xóa nhân viên", $"Xóa nhân viên mã {maNV}");
    }

    public Dictionary<string, long> ThongKeNhanVien()
    {
        var all = GetAll();
        var bbs = new BienBanRepository().GetAll();
        long tongNV = all.Count;
        long dangLam = all.Count(nv => string.Equals("Đang làm việc", nv.TrangThai, StringComparison.OrdinalIgnoreCase));
        return new Dictionary<string, long>
        {
            ["tongNhanVien"] = tongNV,
            ["dangLamViec"] = dangLam,
            ["nghiViec"] = tongNV - dangLam,
            ["tongNgayCong"] = all.Sum(x => (long)x.NgayCong),
            ["tongBienBan"] = bbs.Count,
            ["tongBoiThuong"] = bbs.Sum(x => x.ChiPhiBoiThuong)
        };
    }

    private bool HasRelatedSchedule(string maNV)
    {
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT COUNT(1) FROM tbl_LichLam WHERE MaNV = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", maNV);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "kiểm tra lịch làm liên kết");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return DemoDataStore.LichLams.Any(l => string.Equals(l.MaNV, maNV, StringComparison.OrdinalIgnoreCase));
        }
    }

    private void ValidateNhanVien(NhanVien nv, string? excludeMaNV)
    {
        if (ValidationUtil.IsBlank(nv.MaNV) || ValidationUtil.IsBlank(nv.HoTen) || ValidationUtil.IsBlank(nv.ChucVu))
            throw new ArgumentException("Vui lòng nhập đầy đủ Mã nhân viên, Họ tên và Chức vụ.");
        if (!ValidationUtil.IsValidCccd(nv.Cccd))
            throw new ArgumentException("Số CCCD không hợp lệ (bắt buộc đúng 12 chữ số).");
        if (!ValidationUtil.IsValidVietnamPhone(nv.Sdt))
            throw new ArgumentException("Số điện thoại không hợp lệ (định dạng Việt Nam 10 số, bắt đầu bằng 03/05/07/08/09).");
        if (nv.NgayCong is < 0 or > 31)
            throw new ArgumentException("Số ngày công phải nằm trong khoảng 0 đến 31.");
        if (ExistsByCccd(nv.Cccd, excludeMaNV))
            throw new InvalidOperationException($"Số CCCD '{nv.Cccd}' đã tồn tại ở nhân viên khác.");
        if (ExistsBySdt(nv.Sdt, excludeMaNV))
            throw new InvalidOperationException($"Số điện thoại '{nv.Sdt}' đã được sử dụng bởi nhân viên khác.");
    }
}
