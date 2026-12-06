namespace QuanLyStudioCS.Models;

public class BienBan
{
    public string MaBienBan { get; set; } = string.Empty;
    public string MaNV { get; set; } = string.Empty;
    public string HoTenNV { get; set; } = string.Empty;
    public string NoiDungSuVu { get; set; } = string.Empty;
    public long ChiPhiBoiThuong { get; set; }
    public DateOnly NgayLap { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public BienBan() { }

    public BienBan(string maBienBan, string maNV, string hoTenNV, string noiDungSuVu,
                   long chiPhiBoiThuong, DateOnly ngayLap)
    {
        MaBienBan = maBienBan;
        MaNV = maNV;
        HoTenNV = hoTenNV;
        NoiDungSuVu = noiDungSuVu;
        ChiPhiBoiThuong = chiPhiBoiThuong;
        NgayLap = ngayLap;
    }
}
