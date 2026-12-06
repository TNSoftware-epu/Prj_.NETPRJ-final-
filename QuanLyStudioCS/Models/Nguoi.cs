namespace QuanLyStudioCS.Models;

/// <summary>
/// Lớp trừu tượng cơ sở cho các đối tượng con người trong hệ thống (Nhân viên, Khách hàng).
/// </summary>
public abstract class Nguoi
{
    public string MaDinhDanh { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;

    protected Nguoi() { }

    protected Nguoi(string maDinhDanh, string hoTen, string soDienThoai)
    {
        MaDinhDanh = maDinhDanh;
        HoTen = hoTen;
        SoDienThoai = soDienThoai;
    }

    public virtual void CapNhatThongTin(string hoTen, string soDienThoai)
    {
        HoTen = hoTen;
        SoDienThoai = soDienThoai;
    }
}
