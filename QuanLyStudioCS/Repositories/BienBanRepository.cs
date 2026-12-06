using Microsoft.Data.SqlClient;
using QuanLyStudioCS.Database;
using QuanLyStudioCS.Models;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.Repositories;

public class BienBanRepository
{
    private readonly AuditLogRepository _auditLog = new();

    public List<BienBan> GetAll()
    {
        if (!DbConnection.IsDemoMode)
        {
            const string sql = """
                SELECT bb.MaBienBan, bb.MaNV, nv.HoTen, bb.NoiDungSuVu, bb.ChiPhiBoiThuong, bb.NgayLap
                FROM tbl_BienBan bb
                INNER JOIN tbl_NhanVien nv ON bb.MaNV = nv.MaNV
                ORDER BY bb.NgayLap DESC, bb.MaBienBan DESC
                """;
            var list = new List<BienBan>();
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    DateOnly ngay = r.IsDBNull(5)
                        ? DateOnly.FromDateTime(DateTime.Today)
                        : DateOnly.FromDateTime(r.GetDateTime(5));
                    list.Add(new BienBan(
                        r.GetString(0),
                        r.GetString(1),
                        r.GetString(2),
                        r.GetString(3),
                        r.IsDBNull(4) ? 0L : r.GetInt64(4),
                        ngay));
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "tải danh sách biên bản");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            foreach (var bb in DemoDataStore.BienBans)
                bb.HoTenNV = DemoDataStore.FindTenNhanVien(bb.MaNV);
            return [.. DemoDataStore.BienBans];
        }
    }

    public void Insert(BienBan bb)
    {
        SessionManager.RequireRole("QL Studio", "QL Thiết bị");
        if (ValidationUtil.IsBlank(bb.MaBienBan) || ValidationUtil.IsBlank(bb.MaNV) || ValidationUtil.IsBlank(bb.NoiDungSuVu))
            throw new ArgumentException("Vui lòng nhập đầy đủ Mã biên bản, Nhân viên và Nội dung sự vụ.");
        if (bb.ChiPhiBoiThuong < 0)
            throw new ArgumentException("Chi phí bồi thường không được âm.");

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "INSERT INTO tbl_BienBan (MaBienBan, MaNV, NoiDungSuVu, ChiPhiBoiThuong, NgayLap) VALUES (@id, @nv, @nd, @phi, @ngay)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", bb.MaBienBan.Trim());
                cmd.Parameters.AddWithValue("@nv", bb.MaNV.Trim());
                cmd.Parameters.AddWithValue("@nd", bb.NoiDungSuVu.Trim());
                cmd.Parameters.AddWithValue("@phi", bb.ChiPhiBoiThuong);
                cmd.Parameters.AddWithValue("@ngay", bb.NgayLap.ToDateTime(TimeOnly.MinValue));
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Lập biên bản", $"Lập biên bản {bb.MaBienBan} cho NV {bb.MaNV}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "lập biên bản");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            if (DemoDataStore.BienBans.Any(x => string.Equals(x.MaBienBan, bb.MaBienBan.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Mã biên bản '{bb.MaBienBan}' đã tồn tại.");

            bb.HoTenNV = DemoDataStore.FindTenNhanVien(bb.MaNV.Trim());
            DemoDataStore.BienBans.Add(bb);
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Lập biên bản", $"Lập biên bản {bb.MaBienBan} cho NV {bb.MaNV}");
    }

    public void Delete(string maBienBan)
    {
        SessionManager.RequireRole("QL Studio");
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "DELETE FROM tbl_BienBan WHERE MaBienBan = @id";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", maBienBan);
                cmd.ExecuteNonQuery();
                _auditLog.GhiLog(SessionManager.CurrentUsername, "Xóa biên bản", $"Xóa biên bản {maBienBan}");
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "xóa biên bản");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            DemoDataStore.BienBans.RemoveAll(b => string.Equals(b.MaBienBan, maBienBan, StringComparison.OrdinalIgnoreCase));
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Xóa biên bản", $"Xóa biên bản {maBienBan}");
    }
}
