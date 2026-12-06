using Microsoft.Data.SqlClient;
using QuanLyStudioCS.Database;
using QuanLyStudioCS.Models;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.Repositories;

public class DonHangRepository
{
    private const string SelectJoin = """
        SELECT dh.MaDH, dh.MaKH, dh.MaPhong, dh.MaGoi, dh.NgayChup,
               dh.TongTien, dh.TienCoc, dh.TrangThai,
               kh.HoTen AS TenKH, pc.TenPhong, gc.TenGoi
        FROM tbl_DonHang dh
        INNER JOIN tbl_KhachHang kh    ON dh.MaKH    = kh.MaKH
        INNER JOIN tbl_PhongConcept pc ON dh.MaPhong = pc.MaPhong
        INNER JOIN tbl_GoiChup gc      ON dh.MaGoi   = gc.MaGoi
        """;

    private readonly AuditLogRepository _auditLog = new();

    public List<DonHang> GetAll()
    {
        if (!DbConnection.IsDemoMode)
        {
            string sql = $"{SelectJoin} ORDER BY dh.NgayChup DESC, dh.MaDH DESC";
            var list = new List<DonHang>();
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(MapRow(r));
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "tải danh sách đơn hàng");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            foreach (var dh in DemoDataStore.DonHangs)
            {
                dh.TenKhachHang = DemoDataStore.FindTenKhachHang(dh.MaKH);
                dh.TenPhong = DemoDataStore.FindTenPhong(dh.MaPhong);
                dh.TenGoi = DemoDataStore.FindTenGoi(dh.MaGoi);
            }
            return [.. DemoDataStore.DonHangs];
        }
    }

    public DonHang? GetById(string? maDH)
    {
        if (ValidationUtil.IsBlank(maDH)) return null;
        string clean = maDH!.Trim();
        if (!DbConnection.IsDemoMode)
        {
            string sql = $"{SelectJoin} WHERE dh.MaDH = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", clean);
                using var r = cmd.ExecuteReader();
                return r.Read() ? MapRow(r) : null;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "tra cứu đơn hàng theo mã");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var found = DemoDataStore.DonHangs.FirstOrDefault(x => string.Equals(x.MaDH, clean, StringComparison.OrdinalIgnoreCase));
            if (found is not null)
            {
                found.TenKhachHang = DemoDataStore.FindTenKhachHang(found.MaKH);
                found.TenPhong = DemoDataStore.FindTenPhong(found.MaPhong);
                found.TenGoi = DemoDataStore.FindTenGoi(found.MaGoi);
            }
            return found;
        }
    }

    public void Insert(DonHang dh)
    {
        SessionManager.RequireRole("QL Studio", "NV tư vấn", "Kế toán");
        ValidateDonHang(dh);
        string tt = dh.TrangThai;

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "INSERT INTO tbl_DonHang (MaDH, MaKH, MaPhong, MaGoi, NgayChup, TongTien, TienCoc, TrangThai) VALUES (@id, @kh, @ph, @goi, @ngay, @tong, @coc, @tt)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", dh.MaDH.Trim());
                cmd.Parameters.AddWithValue("@kh", dh.MaKH.Trim());
                cmd.Parameters.AddWithValue("@ph", dh.MaPhong.Trim());
                cmd.Parameters.AddWithValue("@goi", dh.MaGoi.Trim());
                cmd.Parameters.AddWithValue("@ngay", dh.NgayChup);
                cmd.Parameters.AddWithValue("@tong", dh.TongTien);
                cmd.Parameters.AddWithValue("@coc", dh.TienCoc);
                cmd.Parameters.AddWithValue("@tt", tt);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Tạo đơn hàng", $"Tạo đơn hàng {dh.MaDH}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "tạo đơn hàng");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            if (DemoDataStore.DonHangs.Any(x => string.Equals(x.MaDH, dh.MaDH.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Mã đơn hàng '{dh.MaDH}' đã tồn tại.");

            dh.TenKhachHang = DemoDataStore.FindTenKhachHang(dh.MaKH);
            dh.TenPhong = DemoDataStore.FindTenPhong(dh.MaPhong);
            dh.TenGoi = DemoDataStore.FindTenGoi(dh.MaGoi);
            DemoDataStore.DonHangs.Add(dh);
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Tạo đơn hàng", $"Tạo đơn hàng {dh.MaDH}");
    }

    public void Update(DonHang dh)
    {
        SessionManager.RequireRole("QL Studio", "NV tư vấn", "Kế toán");
        var existing = GetById(dh.MaDH) ?? throw new ArgumentException($"Không tìm thấy đơn hàng '{dh.MaDH}'.");
        if (existing.TrangThaiEnum == TrangThaiDonHang.DaHoanTat)
            throw new InvalidOperationException($"Không thể sửa đơn hàng '{dh.MaDH}' vì đơn đã ở trạng thái 'Đã hoàn tất'.");

        ValidateDonHang(dh);
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "UPDATE tbl_DonHang SET MaKH = @kh, MaPhong = @ph, MaGoi = @goi, NgayChup = @ngay, TongTien = @tong, TienCoc = @coc, TrangThai = @tt WHERE MaDH = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@kh", dh.MaKH.Trim());
                cmd.Parameters.AddWithValue("@ph", dh.MaPhong.Trim());
                cmd.Parameters.AddWithValue("@goi", dh.MaGoi.Trim());
                cmd.Parameters.AddWithValue("@ngay", dh.NgayChup);
                cmd.Parameters.AddWithValue("@tong", dh.TongTien);
                cmd.Parameters.AddWithValue("@coc", dh.TienCoc);
                cmd.Parameters.AddWithValue("@tt", dh.TrangThai);
                cmd.Parameters.AddWithValue("@id", dh.MaDH.Trim());
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Sửa đơn hàng", $"Cập nhật đơn hàng {dh.MaDH}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "cập nhật đơn hàng");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var x = DemoDataStore.DonHangs.FirstOrDefault(d => string.Equals(d.MaDH, dh.MaDH, StringComparison.OrdinalIgnoreCase));
            if (x is not null)
            {
                x.MaKH = dh.MaKH;
                x.MaPhong = dh.MaPhong;
                x.MaGoi = dh.MaGoi;
                x.NgayChup = dh.NgayChup;
                x.TongTien = dh.TongTien;
                x.TienCoc = dh.TienCoc;
                x.TrangThaiEnum = dh.TrangThaiEnum;
            }
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Sửa đơn hàng", $"Cập nhật đơn hàng {dh.MaDH}");
    }

    public string HuyDonHang(string maDH, string? lyDo)
    {
        SessionManager.RequireRole("QL Studio", "NV tư vấn");
        if (ValidationUtil.IsBlank(lyDo))
            throw new ArgumentException("Vui lòng nhập lý do hủy đơn hàng.");

        var existing = GetById(maDH) ?? throw new ArgumentException($"Không tìm thấy đơn hàng '{maDH}'.");
        if (existing.TrangThaiEnum is TrangThaiDonHang.DaHoanTat or TrangThaiDonHang.DangChup)
            throw new InvalidOperationException($"Không được phép hủy đơn hàng '{maDH}' đang ở trạng thái '{existing.TrangThai}'.");
        if (existing.TrangThaiEnum == TrangThaiDonHang.DaHuy)
            throw new InvalidOperationException($"Đơn hàng '{maDH}' đã ở trạng thái 'Đã hủy'.");

        string note = $"Chuyển đơn hàng {maDH} -> Đã hủy (Lý do: {lyDo!.Trim()})";
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "UPDATE tbl_DonHang SET TrangThai = N'Đã hủy' WHERE MaDH = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", maDH);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Hủy đơn hàng", note);
                return $"Đã hủy đơn hàng '{maDH}' thành công.";
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "hủy đơn hàng");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var x = DemoDataStore.DonHangs.FirstOrDefault(d => string.Equals(d.MaDH, maDH, StringComparison.OrdinalIgnoreCase));
            if (x is not null) x.TrangThaiEnum = TrangThaiDonHang.DaHuy;
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Hủy đơn hàng", note);
        return $"Đã hủy đơn hàng '{maDH}' thành công.";
    }

    public void ValidateDonHang(DonHang dh)
    {
        if (ValidationUtil.IsBlank(dh.MaDH) || ValidationUtil.IsBlank(dh.MaKH)
            || ValidationUtil.IsBlank(dh.MaPhong) || ValidationUtil.IsBlank(dh.MaGoi))
        {
            throw new ArgumentException("Vui lòng nhập đầy đủ thông tin đơn hàng (Mã ĐH, Khách hàng, Phòng, Gói chụp, Ngày chụp).");
        }
        if (dh.TongTien <= 0)
            throw new ArgumentException("Tổng tiền đơn hàng phải lớn hơn 0.");
        if (dh.TienCoc < 0 || dh.TienCoc > dh.TongTien)
            throw new ArgumentException("Tiền đặt cọc phải nằm trong khoảng từ 0 đến Tổng tiền đơn hàng.");

        if (dh.TrangThaiEnum is TrangThaiDonHang.DaDatCoc or TrangThaiDonHang.DangChup or TrangThaiDonHang.DaHoanTat
            && dh.TienCoc * 100L < dh.TongTien * 30L)
        {
            long minCoc = (dh.TongTien * 30L + 99L) / 100L;
            throw new ArgumentException($"Đơn hàng ở trạng thái '{dh.TrangThai}' yêu cầu tiền đặt cọc tối thiểu 30% tổng tiền (>= {FormatUtil.FormatVnd(minCoc)}).");
        }
    }

    private static DonHang MapRow(SqlDataReader r)
    {
        var dh = new DonHang(
            r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3),
            r.IsDBNull(4) ? DateTime.Now : r.GetDateTime(4),
            r.GetInt64(5), r.GetInt64(6), r.GetString(7))
        {
            TenKhachHang = r.GetString(8),
            TenPhong = r.GetString(9),
            TenGoi = r.GetString(10)
        };
        return dh;
    }
}
