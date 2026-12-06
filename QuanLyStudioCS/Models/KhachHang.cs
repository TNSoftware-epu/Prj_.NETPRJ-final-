namespace QuanLyStudioCS.Models;

public class KhachHang : Nguoi
{
    public string MaKH
    {
        get => MaDinhDanh;
        set => MaDinhDanh = value;
    }

    public string Sdt
    {
        get => SoDienThoai;
        set => SoDienThoai = value;
    }

    public string Email { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;

    public KhachHang() { }

    public KhachHang(string maKH, string hoTen, string sdt, string? email, string? diaChi)
        : base(maKH, hoTen, sdt)
    {
        Email = email ?? string.Empty;
        DiaChi = diaChi ?? string.Empty;
    }

    public override string ToString() => $"{MaKH} - {HoTen} ({Sdt})";
}
