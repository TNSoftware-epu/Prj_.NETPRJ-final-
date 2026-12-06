using Microsoft.Data.SqlClient;
using QuanLyStudioCS.Database;
using QuanLyStudioCS.Models;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.Repositories;

public class PhongConceptRepository
{
    public List<PhongConcept> GetAll()
    {
        if (!DbConnection.IsDemoMode)
        {
            const string sql = "SELECT MaPhong, TenPhong, GiaTheoGio, TrangThai FROM tbl_PhongConcept ORDER BY MaPhong";
            var list = new List<PhongConcept>();
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new PhongConcept(r.GetString(0), r.GetString(1), r.GetInt64(2), r.GetString(3)));
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "tải danh sách phòng concept");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            return [.. DemoDataStore.PhongConcepts];
        }
    }

    public void Insert(PhongConcept p)
    {
        SessionManager.RequireRole("QL Studio", "QL Thiết bị");
        if (ValidationUtil.IsBlank(p.MaPhong) || ValidationUtil.IsBlank(p.TenPhong) || p.GiaTheoGio < 0)
            throw new ArgumentException("Thông tin phòng concept không hợp lệ.");

        if (!DbConnection.IsDemoMode)
        {
            const string sql = "INSERT INTO tbl_PhongConcept (MaPhong, TenPhong, GiaTheoGio, TrangThai) VALUES (@id, @ten, @gia, @tt)";
            try
            {
                using var conn = DbConnection.OpenConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", p.MaPhong.Trim());
                cmd.Parameters.AddWithValue("@ten", p.TenPhong.Trim());
                cmd.Parameters.AddWithValue("@gia", p.GiaTheoGio);
                cmd.Parameters.AddWithValue("@tt", p.TrangThai);
                cmd.ExecuteNonQuery();
                return;
            }
            catch (SqlException ex)
            {
                throw DbConnection.TranslateSqlException(ex, "thêm phòng concept");
            }
        }

        lock (DemoDataStore.SyncRoot)
        {
            DemoDataStore.PhongConcepts.Add(p);
        }
    }
}
