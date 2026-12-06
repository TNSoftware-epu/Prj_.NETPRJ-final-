using Microsoft.Data.SqlClient;
using QuanLyStudioCS.Database;
using QuanLyStudioCS.Models;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.Repositories;

public class LichLamRepository
{
    private readonly AuditLogRepository _auditLog = new();

    public List<LichLam> GetAll() => Filter(null, null);

    public List<LichLam> Filter(string? maNV, DateOnly? ngayLam)
    {
        if (!DbConnection.IsDemoMode)
        {
            const string sql = """
                SELECT ll.MaLich, ll.MaNV, nv.HoTen, ll.MaDH, ll.NgayLam, ll.CaLam, ll.TrangThaiDoiCa
                FROM tbl_LichLam ll
                INNER JOIN tbl_NhanVien nv ON ll.MaNV = nv.MaNV
                WHERE (@nv IS NULL OR ll.MaNV = @nv) AND (@ngay IS NULL OR ll.NgayLam = @ngay)
                ORDER BY ll.NgayLam DESC, ll.CaLam
                """;
            var list = new List<LichLam>();
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nv", (object?)maNV ?? DBNull.Value);
                cmd.Parameters.Add("@ngay", System.Data.SqlDbType.Date).Value =
                    ngayLam.HasValue ? ngayLam.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value;

                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    DateOnly d = r.IsDBNull(4)
                        ? DateOnly.FromDateTime(DateTime.Today)
                        : DateOnly.FromDateTime(r.GetDateTime(4));
                    list.Add(new LichLam(
                        r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3),
                        d, r.GetString(5), r.IsDBNull(6) ? "Không" : r.GetString(6)));
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "lọc lịch làm việc");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var res = DemoDataStore.LichLams
                .Where(ll => (maNV is null || string.Equals(ll.MaNV, maNV, StringComparison.OrdinalIgnoreCase))
                          && (!ngayLam.HasValue || ll.NgayLam == ngayLam.Value))
                .ToList();
            foreach (var ll in res)
                ll.HoTenNV = DemoDataStore.FindTenNhanVien(ll.MaNV);
            return res;
        }
    }

    public bool IsTrungCa(string maNV, DateOnly ngayLam, string caLam, string? excludeMaLich = null)
    {
        if (!DbConnection.IsDemoMode)
        {
            const string sql = """
                SELECT COUNT(1) FROM tbl_LichLam
                WHERE MaNV = @nv AND NgayLam = @ngay AND CaLam = @ca AND (@ex IS NULL OR MaLich <> @ex)
                """;
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nv", maNV.Trim());
                cmd.Parameters.Add("@ngay", System.Data.SqlDbType.Date).Value = ngayLam.ToDateTime(TimeOnly.MinValue);
                cmd.Parameters.AddWithValue("@ca", caLam.Trim());
                cmd.Parameters.AddWithValue("@ex", (object?)excludeMaLich ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "kiểm tra trùng ca làm");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return DemoDataStore.LichLams.Any(ll =>
                string.Equals(ll.MaNV, maNV.Trim(), StringComparison.OrdinalIgnoreCase)
                && ll.NgayLam == ngayLam
                && string.Equals(ll.CaLam, caLam.Trim(), StringComparison.OrdinalIgnoreCase)
                && (excludeMaLich is null || !string.Equals(ll.MaLich, excludeMaLich, StringComparison.OrdinalIgnoreCase)));
        }
    }

    public void Insert(LichLam ll)
    {
        SessionManager.RequireRole("QL Studio", "NV tư vấn");
        ValidateLichLam(ll, null);
        string doiCa = ValidationUtil.IsBlank(ll.TrangThaiDoiCa) ? "Không" : ll.TrangThaiDoiCa;

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "INSERT INTO tbl_LichLam (MaLich, MaNV, MaDH, NgayLam, CaLam, TrangThaiDoiCa) VALUES (@id, @nv, @dh, @ngay, @ca, @dc)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", ll.MaLich.Trim());
                cmd.Parameters.AddWithValue("@nv", ll.MaNV.Trim());
                cmd.Parameters.AddWithValue("@dh", ll.MaDH.Trim());
                cmd.Parameters.Add("@ngay", System.Data.SqlDbType.Date).Value = ll.NgayLam.ToDateTime(TimeOnly.MinValue);
                cmd.Parameters.AddWithValue("@ca", ll.CaLam.Trim());
                cmd.Parameters.AddWithValue("@dc", doiCa);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Thêm lịch làm", $"Phân công {ll.MaNV} ngày {ll.NgayLam} ({ll.CaLam})");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "thêm lịch làm");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            if (DemoDataStore.LichLams.Any(x => string.Equals(x.MaLich, ll.MaLich.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Mã lịch làm '{ll.MaLich}' đã tồn tại.");
            ll.TrangThaiDoiCa = doiCa;
            ll.HoTenNV = DemoDataStore.FindTenNhanVien(ll.MaNV.Trim());
            DemoDataStore.LichLams.Add(ll);
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Thêm lịch làm", $"Phân công {ll.MaNV} ngày {ll.NgayLam} ({ll.CaLam})");
    }

    public void Update(LichLam ll)
    {
        SessionManager.RequireRole("QL Studio", "NV tư vấn");
        ValidateLichLam(ll, ll.MaLich);

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "UPDATE tbl_LichLam SET MaNV = @nv, MaDH = @dh, NgayLam = @ngay, CaLam = @ca, TrangThaiDoiCa = @dc WHERE MaLich = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nv", ll.MaNV.Trim());
                cmd.Parameters.AddWithValue("@dh", ll.MaDH.Trim());
                cmd.Parameters.Add("@ngay", System.Data.SqlDbType.Date).Value = ll.NgayLam.ToDateTime(TimeOnly.MinValue);
                cmd.Parameters.AddWithValue("@ca", ll.CaLam.Trim());
                cmd.Parameters.AddWithValue("@dc", ll.TrangThaiDoiCa);
                cmd.Parameters.AddWithValue("@id", ll.MaLich.Trim());
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Sửa lịch làm", $"Cập nhật lịch {ll.MaLich}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "cập nhật lịch làm");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var x = DemoDataStore.LichLams.FirstOrDefault(l => string.Equals(l.MaLich, ll.MaLich, StringComparison.OrdinalIgnoreCase));
            if (x is not null)
            {
                x.MaNV = ll.MaNV.Trim();
                x.HoTenNV = DemoDataStore.FindTenNhanVien(ll.MaNV.Trim());
                x.MaDH = ll.MaDH.Trim();
                x.NgayLam = ll.NgayLam;
                x.CaLam = ll.CaLam.Trim();
                x.TrangThaiDoiCa = ll.TrangThaiDoiCa;
            }
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Sửa lịch làm", $"Cập nhật lịch {ll.MaLich}");
    }

    public void Delete(string maLich)
    {
        SessionManager.RequireRole("QL Studio");
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "DELETE FROM tbl_LichLam WHERE MaLich = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", maLich);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Xóa lịch làm", $"Xóa lịch làm {maLich}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "xóa lịch làm");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            DemoDataStore.LichLams.RemoveAll(l => string.Equals(l.MaLich, maLich, StringComparison.OrdinalIgnoreCase));
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Xóa lịch làm", $"Xóa lịch làm {maLich}");
    }

    public void DuyetDoiCa(string maLich, string trangThaiMoi)
    {
        SessionManager.RequireRole("QL Studio");
        if (trangThaiMoi is not ("Đã duyệt" or "Từ chối"))
            throw new ArgumentException("Trạng thái duyệt đổi ca phải là 'Đã duyệt' hoặc 'Từ chối'.");

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "UPDATE tbl_LichLam SET TrangThaiDoiCa = @tt WHERE MaLich = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tt", trangThaiMoi);
                cmd.Parameters.AddWithValue("@id", maLich);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Duyệt đổi ca", $"Lịch {maLich} -> {trangThaiMoi}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "duyệt đổi ca");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            var x = DemoDataStore.LichLams.FirstOrDefault(l => string.Equals(l.MaLich, maLich, StringComparison.OrdinalIgnoreCase));
            if (x is not null) x.TrangThaiDoiCa = trangThaiMoi;
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Duyệt đổi ca", $"Lịch {maLich} -> {trangThaiMoi}");
    }

    private void ValidateLichLam(LichLam ll, string? excludeMaLich)
    {
        if (ValidationUtil.IsBlank(ll.MaLich) || ValidationUtil.IsBlank(ll.MaNV)
            || ValidationUtil.IsBlank(ll.MaDH) || ValidationUtil.IsBlank(ll.CaLam))
        {
            throw new ArgumentException("Vui lòng nhập đầy đủ Mã lịch, Nhân viên, Đơn hàng, Ngày làm và Ca làm.");
        }
        if (IsTrungCa(ll.MaNV, ll.NgayLam, ll.CaLam, excludeMaLich))
            throw new InvalidOperationException($"Nhân viên '{ll.MaNV}' đã có lịch làm vào ngày {ll.NgayLam:yyyy-MM-dd} ({ll.CaLam}). Không thể xếp trùng ca!");
    }
}
