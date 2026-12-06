namespace QuanLyStudioCS.Models;

public class TaiKhoan
{
    public string MaTK { get; set; } = string.Empty;
    public string MaNV { get; set; } = string.Empty;
    public string HoTenNV { get; set; } = string.Empty;
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhauHash { get; set; } = string.Empty;
    public string VaiTro { get; set; } = string.Empty;
    public string TrangThai { get; set; } = "Hoạt động";

    public TaiKhoan() { }

    public TaiKhoan(string maTK, string maNV, string hoTenNV, string tenDangNhap,
                    string matKhauHash, string vaiTro, string trangThai)
    {
        MaTK = maTK;
        MaNV = maNV;
        HoTenNV = hoTenNV;
        TenDangNhap = tenDangNhap;
        MatKhauHash = matKhauHash;
        VaiTro = vaiTro;
        TrangThai = trangThai;
    }

    public override string ToString() => $"{TenDangNhap} ({VaiTro})";
}
