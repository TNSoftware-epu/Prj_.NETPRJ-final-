namespace QuanLyStudioCS.Models;

public class AuditLog
{
    public int MaLog { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;
    public string HanhDong { get; set; } = string.Empty;
    public string ChiTiet { get; set; } = string.Empty;
    public DateTime ThoiGian { get; set; } = DateTime.Now;

    public AuditLog() { }

    public AuditLog(int maLog, string tenDangNhap, string hanhDong, string? chiTiet, DateTime thoiGian)
    {
        MaLog = maLog;
        TenDangNhap = tenDangNhap;
        HanhDong = hanhDong;
        ChiTiet = chiTiet ?? string.Empty;
        ThoiGian = thoiGian;
    }
}
