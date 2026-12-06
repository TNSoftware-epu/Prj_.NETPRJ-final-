using Microsoft.Data.SqlClient;
using QuanLyStudioCS.Database;
using QuanLyStudioCS.Models;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.Repositories;

public class GoiChupRepository
{
    private readonly AuditLogRepository _auditLog = new();

    public List<GoiChup> GetAll()
    {
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT MaGoi, TenGoi, GiaGoi, SoAnhChinhSua, TrangThai FROM tbl_GoiChup ORDER BY MaGoi";
            var list = new List<GoiChup>();
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new GoiChup(r.GetString(0), r.GetString(1), r.GetInt64(2), r.GetInt32(3), r.GetString(4)));
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "tải danh sách gói chụp");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return [.. DemoDataStore.GoiChups];
        }
    }

    public bool ExistsByTenGoi(string tenGoi, string? excludeMaGoi = null)
    {
        string clean = tenGoi.Trim();
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT COUNT(1) FROM tbl_GoiChup WHERE TenGoi = @ten AND (@ex IS NULL OR MaGoi <> @ex)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ten", clean);
                cmd.Parameters.AddWithValue("@ex", (object?)excludeMaGoi ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "kiểm tra trùng tên gói chụp");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return DemoDataStore.GoiChups.Any(g =>
                string.Equals(g.TenGoi, clean, StringComparison.OrdinalIgnoreCase)
                && (excludeMaGoi is null || !string.Equals(g.MaGoi, excludeMaGoi, StringComparison.OrdinalIgnoreCase)));
        }
    }

    public bool IsUsedInOrders(string maGoi)
    {
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT COUNT(1) FROM tbl_DonHang WHERE MaGoi = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", maGoi);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "kiểm tra gói chụp trong đơn hàng");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return DemoDataStore.DonHangs.Any(dh => string.Equals(dh.MaGoi, maGoi, StringComparison.OrdinalIgnoreCase));
        }
    }

    public void Insert(GoiChup goi)
    {
        SessionManager.RequireRole("QL Studio");
        ValidateGoiChup(goi, null);
        string tt = ValidationUtil.IsBlank(goi.TrangThai) ? "Đang kinh doanh" : goi.TrangThai;

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "INSERT INTO tbl_GoiChup (MaGoi, TenGoi, GiaGoi, SoAnhChinhSua, TrangThai) VALUES (@id, @ten, @gia, @so, @tt)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", goi.MaGoi.Trim());
                cmd.Parameters.AddWithValue("@ten", goi.TenGoi.Trim());
                cmd.Parameters.AddWithValue("@gia", goi.GiaGoi);
                cmd.Parameters.AddWithValue("@so", goi.SoAnhChinhSua);
                cmd.Parameters.AddWithValue("@tt", tt);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Thêm gói chụp", $"Thêm gói {goi.MaGoi} - {goi.TenGoi}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "thêm gói chụp");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            if (DemoDataStore.GoiChups.Any(x => string.Equals(x.MaGoi, goi.MaGoi.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Mã gói chụp '{goi.MaGoi}' đã tồn tại.");
            goi.TrangThai = tt;
            DemoDataStore.GoiChups.Add(goi);
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Thêm gói chụp", $"Thêm gói {goi.MaGoi} - {goi.TenGoi}");
    }

    public void Update(GoiChup goi)
    {
        SessionManager.RequireRole("QL Studio");
        ValidateGoiChup(goi, goi.MaGoi);

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "UPDATE tbl_GoiChup SET TenGoi = @ten, GiaGoi = @gia, SoAnhChinhSua = @so, TrangThai = @tt WHERE MaGoi = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ten", goi.TenGoi.Trim());
                cmd.Parameters.AddWithValue("@gia", goi.GiaGoi);
                cmd.Parameters.AddWithValue("@so", goi.SoAnhChinhSua);
                cmd.Parameters.AddWithValue("@tt", goi.TrangThai);
                cmd.Parameters.AddWithValue("@id", goi.MaGoi.Trim());
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Cập nhật gói chụp", $"Cập nhật gói {goi.MaGoi} - {goi.TenGoi}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "cập nhật gói chụp");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var x = DemoDataStore.GoiChups.FirstOrDefault(g => string.Equals(g.MaGoi, goi.MaGoi, StringComparison.OrdinalIgnoreCase));
            if (x is not null)
            {
                x.TenGoi = goi.TenGoi.Trim();
                x.GiaGoi = goi.GiaGoi;
                x.SoAnhChinhSua = goi.SoAnhChinhSua;
                x.TrangThai = goi.TrangThai;
            }
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Cập nhật gói chụp", $"Cập nhật gói {goi.MaGoi} - {goi.TenGoi}");
    }

    public string XoaHoacNgungSuDung(string maGoi)
    {
        SessionManager.RequireRole("QL Studio");
        if (IsUsedInOrders(maGoi))
        {
            if (!DbConnection.IsDemoMode)
            {
                const string sql = "UPDATE tbl_GoiChup SET TrangThai = N'Ngừng sử dụng' WHERE MaGoi = @id";
                try
                {
                    using var conn = DbConnection.OpenConnection();
                    using var cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", maGoi);
                    cmd.ExecuteNonQuery();
                    _auditLog.GhiLog(SessionManager.CurrentUsername, "Ngừng sử dụng gói chụp", $"Gói {maGoi} đã có đơn hàng -> Ngừng sử dụng");
                    return $"Gói chụp '{maGoi}' đã được sử dụng trong đơn hàng nên hệ thống tự động chuyển sang trạng thái 'Ngừng sử dụng'.";
                }
                catch (SqlException ex)
                {
                    throw DbConnection.TranslateSqlException(ex, "ngừng sử dụng gói chụp");
                }
            }

            lock (DemoDataStore.SyncRoot)
            {
                var g = DemoDataStore.GoiChups.FirstOrDefault(x => string.Equals(x.MaGoi, maGoi, StringComparison.OrdinalIgnoreCase));
                if (g is not null) g.TrangThai = "Ngừng sử dụng";
            }
            _auditLog.GhiLog(SessionManager.CurrentUsername, "Ngừng sử dụng gói chụp", $"Gói {maGoi} đã có đơn hàng -> Ngừng sử dụng");
            return $"Gói chụp '{maGoi}' đã được sử dụng trong đơn hàng nên hệ thống tự động chuyển sang trạng thái 'Ngừng sử dụng'.";
        }

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "DELETE FROM tbl_GoiChup WHERE MaGoi = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", maGoi);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Xóa gói chụp", $"Xóa gói chưa sử dụng: {maGoi}");
                return $"Đã xóa gói chụp '{maGoi}' thành công.";
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "xóa gói chụp");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            DemoDataStore.GoiChups.RemoveAll(g => string.Equals(g.MaGoi, maGoi, StringComparison.OrdinalIgnoreCase));
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Xóa gói chụp", $"Xóa gói chưa sử dụng: {maGoi}");
        return $"Đã xóa gói chụp '{maGoi}' thành công.";
    }

    private void ValidateGoiChup(GoiChup goi, string? excludeMaGoi)
    {
        if (ValidationUtil.IsBlank(goi.MaGoi) || ValidationUtil.IsBlank(goi.TenGoi))
            throw new ArgumentException("Vui lòng nhập đầy đủ Mã gói và Tên gói chụp.");
        if (goi.GiaGoi <= 0)
            throw new ArgumentException("Giá gói chụp phải lớn hơn 0.");
        if (goi.SoAnhChinhSua < 0)
            throw new ArgumentException("Số ảnh chỉnh sửa không được âm.");
        if (ExistsByTenGoi(goi.TenGoi, excludeMaGoi))
            throw new InvalidOperationException($"Tên gói chụp '{goi.TenGoi}' đã tồn tại.");
    }
}
