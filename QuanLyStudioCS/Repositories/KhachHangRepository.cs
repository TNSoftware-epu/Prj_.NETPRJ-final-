using Microsoft.Data.SqlClient;
using QuanLyStudioCS.Database;
using QuanLyStudioCS.Models;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.Repositories;

public class KhachHangRepository
{
    private readonly AuditLogRepository _auditLog = new();

    public List<KhachHang> GetAll()
    {
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT MaKH, HoTen, SDT, Email, DiaChi FROM tbl_KhachHang ORDER BY MaKH";
            var list = new List<KhachHang>();
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new KhachHang(
                        r.GetString(0), r.GetString(1), r.GetString(2),
                        r.IsDBNull(3) ? null : r.GetString(3),
                        r.IsDBNull(4) ? null : r.GetString(4)));
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "tải danh sách khách hàng");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return [.. DemoDataStore.KhachHangs];
        }
    }

    public KhachHang? FindBySdt(string? sdt)
    {
        if (ValidationUtil.IsBlank(sdt)) return null;
        string clean = sdt!.Trim();
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT MaKH, HoTen, SDT, Email, DiaChi FROM tbl_KhachHang WHERE SDT = @s";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@s", clean);
                using var r = cmd.ExecuteReader();
                return r.Read()
                    ? new KhachHang(r.GetString(0), r.GetString(1), r.GetString(2),
                                    r.IsDBNull(3) ? null : r.GetString(3),
                                    r.IsDBNull(4) ? null : r.GetString(4))
                    : null;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "tra cứu khách hàng theo SĐT");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return DemoDataStore.KhachHangs.FirstOrDefault(x => string.Equals(x.Sdt, clean, StringComparison.Ordinal));
        }
    }

    public bool ExistsBySdt(string sdt, string? excludeMaKH = null)
    {
        string clean = sdt.Trim();
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT COUNT(1) FROM tbl_KhachHang WHERE SDT = @s AND (@ex IS NULL OR MaKH <> @ex)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@s", clean);
                cmd.Parameters.AddWithValue("@ex", (object?)excludeMaKH ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "kiểm tra trùng SĐT khách hàng");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return DemoDataStore.KhachHangs.Any(kh =>
                string.Equals(kh.Sdt, clean, StringComparison.Ordinal)
                && (excludeMaKH is null || !string.Equals(kh.MaKH, excludeMaKH, StringComparison.OrdinalIgnoreCase)));
        }
    }

    public bool HasOrders(string maKH)
    {
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT COUNT(1) FROM tbl_DonHang WHERE MaKH = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", maKH);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "kiểm tra đơn hàng của khách hàng");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return DemoDataStore.DonHangs.Any(dh => string.Equals(dh.MaKH, maKH, StringComparison.OrdinalIgnoreCase));
        }
    }

    public void Insert(KhachHang kh)
    {
        SessionManager.RequireRole("QL Studio", "NV tư vấn");
        ValidateKhachHang(kh, null);

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "INSERT INTO tbl_KhachHang (MaKH, HoTen, SDT, Email, DiaChi) VALUES (@id, @ten, @sdt, @em, @dc)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", kh.MaKH.Trim());
                cmd.Parameters.AddWithValue("@ten", kh.HoTen.Trim());
                cmd.Parameters.AddWithValue("@sdt", kh.Sdt.Trim());
                cmd.Parameters.AddWithValue("@em", string.IsNullOrWhiteSpace(kh.Email) ? DBNull.Value : kh.Email.Trim());
                cmd.Parameters.AddWithValue("@dc", string.IsNullOrWhiteSpace(kh.DiaChi) ? DBNull.Value : kh.DiaChi.Trim());
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Thêm khách hàng", $"Thêm khách hàng {kh.MaKH} - {kh.HoTen}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "thêm khách hàng");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            if (DemoDataStore.KhachHangs.Any(x => string.Equals(x.MaKH, kh.MaKH.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Mã khách hàng '{kh.MaKH}' đã tồn tại.");
            DemoDataStore.KhachHangs.Add(kh);
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Thêm khách hàng", $"Thêm khách hàng {kh.MaKH} - {kh.HoTen}");
    }

    public void SaveWithOrder(KhachHang kh, bool isNewCustomer, DonHang dh)
    {
        SessionManager.RequireRole("QL Studio", "NV tư vấn");
        ValidateKhachHang(kh, isNewCustomer ? null : kh.MaKH);
        new DonHangRepository().ValidateDonHang(dh);
        string tt = dh.TrangThai;

        if (!DbConnection.IsDemoMode)
        {
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var tx = conn.BeginTransaction();
                try
                {
                    if (isNewCustomer)
                    {
                        const string sqlKH = "INSERT INTO tbl_KhachHang (MaKH, HoTen, SDT, Email, DiaChi) VALUES (@id, @ten, @sdt, @em, @dc)";
                        using var cmd = new SqlCommand(sqlKH, conn, tx);
                        cmd.Parameters.AddWithValue("@id", kh.MaKH.Trim());
                        cmd.Parameters.AddWithValue("@ten", kh.HoTen.Trim());
                        cmd.Parameters.AddWithValue("@sdt", kh.Sdt.Trim());
                        cmd.Parameters.AddWithValue("@em", string.IsNullOrWhiteSpace(kh.Email) ? DBNull.Value : kh.Email.Trim());
                        cmd.Parameters.AddWithValue("@dc", string.IsNullOrWhiteSpace(kh.DiaChi) ? DBNull.Value : kh.DiaChi.Trim());
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        const string sqlKH = "UPDATE tbl_KhachHang SET HoTen = @ten, SDT = @sdt, Email = @em, DiaChi = @dc WHERE MaKH = @id";
                        using var cmd = new SqlCommand(sqlKH, conn, tx);
                        cmd.Parameters.AddWithValue("@ten", kh.HoTen.Trim());
                        cmd.Parameters.AddWithValue("@sdt", kh.Sdt.Trim());
                        cmd.Parameters.AddWithValue("@em", string.IsNullOrWhiteSpace(kh.Email) ? DBNull.Value : kh.Email.Trim());
                        cmd.Parameters.AddWithValue("@dc", string.IsNullOrWhiteSpace(kh.DiaChi) ? DBNull.Value : kh.DiaChi.Trim());
                        cmd.Parameters.AddWithValue("@id", kh.MaKH.Trim());
                        cmd.ExecuteNonQuery();
                    }

                    const string sqlDH = "INSERT INTO tbl_DonHang (MaDH, MaKH, MaPhong, MaGoi, NgayChup, TongTien, TienCoc, TrangThai) VALUES (@dh, @kh, @ph, @goi, @ngay, @tong, @coc, @tt)";
                    using (var cmd = new SqlCommand(sqlDH, conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@dh", dh.MaDH.Trim());
                        cmd.Parameters.AddWithValue("@kh", kh.MaKH.Trim());
                        cmd.Parameters.AddWithValue("@ph", dh.MaPhong.Trim());
                        cmd.Parameters.AddWithValue("@goi", dh.MaGoi.Trim());
                        cmd.Parameters.AddWithValue("@ngay", dh.NgayChup);
                        cmd.Parameters.AddWithValue("@tong", dh.TongTien);
                        cmd.Parameters.AddWithValue("@coc", dh.TienCoc);
                        cmd.Parameters.AddWithValue("@tt", tt);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    _auditLog.GhiLog(SessionManager.CurrentUsername, "Lưu KH kèm đơn hàng", $"KH {kh.MaKH} + Đơn hàng {dh.MaDH}");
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
                throw DbConnection.TranslateSqlException(ex, "lưu khách hàng kèm đơn hàng");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            if (isNewCustomer && DemoDataStore.KhachHangs.Any(x => string.Equals(x.MaKH, kh.MaKH.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Mã khách hàng '{kh.MaKH}' đã tồn tại.");
            if (DemoDataStore.DonHangs.Any(x => string.Equals(x.MaDH, dh.MaDH.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Mã đơn hàng '{dh.MaDH}' đã tồn tại.");

            if (isNewCustomer)
            {
                DemoDataStore.KhachHangs.Add(kh);
            }
            else
            {
                var existing = DemoDataStore.KhachHangs.FirstOrDefault(x => string.Equals(x.MaKH, kh.MaKH, StringComparison.OrdinalIgnoreCase));
                if (existing is not null)
                {
                    existing.CapNhatThongTin(kh.HoTen.Trim(), kh.Sdt.Trim());
                    existing.Email = kh.Email.Trim();
                    existing.DiaChi = kh.DiaChi.Trim();
                }
            }

            dh.TenKhachHang = kh.HoTen.Trim();
            dh.TenPhong = DemoDataStore.FindTenPhong(dh.MaPhong);
            dh.TenGoi = DemoDataStore.FindTenGoi(dh.MaGoi);
            DemoDataStore.DonHangs.Add(dh);
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Lưu KH kèm đơn hàng", $"KH {kh.MaKH} + Đơn hàng {dh.MaDH}");
    }

    public void Update(KhachHang kh)
    {
        SessionManager.RequireRole("QL Studio", "NV tư vấn");
        ValidateKhachHang(kh, kh.MaKH);

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "UPDATE tbl_KhachHang SET HoTen = @ten, SDT = @sdt, Email = @em, DiaChi = @dc WHERE MaKH = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ten", kh.HoTen.Trim());
                cmd.Parameters.AddWithValue("@sdt", kh.Sdt.Trim());
                cmd.Parameters.AddWithValue("@em", string.IsNullOrWhiteSpace(kh.Email) ? DBNull.Value : kh.Email.Trim());
                cmd.Parameters.AddWithValue("@dc", string.IsNullOrWhiteSpace(kh.DiaChi) ? DBNull.Value : kh.DiaChi.Trim());
                cmd.Parameters.AddWithValue("@id", kh.MaKH.Trim());
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Cập nhật khách hàng", $"Cập nhật khách hàng {kh.MaKH} - {kh.HoTen}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "cập nhật khách hàng");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var existing = DemoDataStore.KhachHangs.FirstOrDefault(x => string.Equals(x.MaKH, kh.MaKH, StringComparison.OrdinalIgnoreCase));
            if (existing is not null)
            {
                existing.CapNhatThongTin(kh.HoTen.Trim(), kh.Sdt.Trim());
                existing.Email = kh.Email.Trim();
                existing.DiaChi = kh.DiaChi.Trim();
            }
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Cập nhật khách hàng", $"Cập nhật khách hàng {kh.MaKH} - {kh.HoTen}");
    }

    public void Delete(string maKH)
    {
        SessionManager.RequireRole("QL Studio", "NV tư vấn");
        if (HasOrders(maKH))
            throw new InvalidOperationException($"Không thể xóa khách hàng '{maKH}' vì đang tồn tại đơn hàng liên kết trong hệ thống.");

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "DELETE FROM tbl_KhachHang WHERE MaKH = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", maKH);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Xóa khách hàng", $"Xóa khách hàng {maKH}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "xóa khách hàng");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            DemoDataStore.KhachHangs.RemoveAll(k => string.Equals(k.MaKH, maKH, StringComparison.OrdinalIgnoreCase));
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Xóa khách hàng", $"Xóa khách hàng {maKH}");
    }

    private void ValidateKhachHang(KhachHang kh, string? excludeMaKH)
    {
        if (ValidationUtil.IsBlank(kh.MaKH) || ValidationUtil.IsBlank(kh.HoTen))
            throw new ArgumentException("Vui lòng nhập đầy đủ Mã khách hàng và Họ tên.");
        if (!ValidationUtil.IsValidVietnamPhone(kh.Sdt))
            throw new ArgumentException("Số điện thoại không đúng định dạng Việt Nam (10 số, đầu 03/05/07/08/09 hoặc +84).");
        if (!ValidationUtil.IsValidEmailOrEmpty(kh.Email))
            throw new ArgumentException("Địa chỉ Email không hợp lệ.");
        if (ExistsBySdt(kh.Sdt, excludeMaKH))
            throw new InvalidOperationException($"Số điện thoại '{kh.Sdt}' đã thuộc về một khách hàng khác.");
    }
}
