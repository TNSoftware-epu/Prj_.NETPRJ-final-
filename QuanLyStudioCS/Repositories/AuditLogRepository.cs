using Microsoft.Data.SqlClient;
using QuanLyStudioCS.Database;
using QuanLyStudioCS.Models;

namespace QuanLyStudioCS.Repositories;

public class AuditLogRepository
{
    public void GhiLog(string tenDangNhap, string hanhDong, string? chiTiet)
    {
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "INSERT INTO tbl_AuditLog (TenDangNhap, HanhDong, ChiTiet) VALUES (@u, @a, @d)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u", tenDangNhap);
                cmd.Parameters.AddWithValue("@a", hanhDong);
                cmd.Parameters.AddWithValue("@d", (object?)chiTiet ?? DBNull.Value);
                cmd.ExecuteNonQuery();
                return;
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"[AuditLog] Không ghi được nhật ký vào SQL Server: {ex.Message}");
                return;
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            DemoDataStore.AuditLogs.Insert(0, new AuditLog(
                DemoDataStore.NextLogId(), tenDangNhap, hanhDong, chiTiet, DateTime.Now));
        }
    }

    public List<AuditLog> GetAll()
    {
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT MaLog, TenDangNhap, HanhDong, ChiTiet, ThoiGian FROM tbl_AuditLog ORDER BY ThoiGian DESC, MaLog DESC";
            var list = new List<AuditLog>();
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new AuditLog(
                        r.GetInt32(0),
                        r.GetString(1),
                        r.GetString(2),
                        r.IsDBNull(3) ? string.Empty : r.GetString(3),
                        r.IsDBNull(4) ? DateTime.Now : r.GetDateTime(4)));
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "tải nhật ký hệ thống");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return DemoDataStore.AuditLogs.OrderByDescending(x => x.MaLog).ToList();
        }
    }
}
