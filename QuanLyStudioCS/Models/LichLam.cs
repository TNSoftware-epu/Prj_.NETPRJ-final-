namespace QuanLyStudioCS.Models;

public class LichLam
{
    public string MaLich { get; set; } = string.Empty;
    public string MaNV { get; set; } = string.Empty;
    public string HoTenNV { get; set; } = string.Empty;
    public string MaDH { get; set; } = string.Empty;
    public DateOnly NgayLam { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string CaLam { get; set; } = string.Empty;
    public string TrangThaiDoiCa { get; set; } = "Không";

    public LichLam() { }

    public LichLam(string maLich, string maNV, string hoTenNV, string maDH,
                   DateOnly ngayLam, string caLam, string? trangThaiDoiCa)
    {
        MaLich = maLich;
        MaNV = maNV;
        HoTenNV = hoTenNV;
        MaDH = maDH;
        NgayLam = ngayLam;
        CaLam = caLam;
        TrangThaiDoiCa = string.IsNullOrWhiteSpace(trangThaiDoiCa) ? "Không" : trangThaiDoiCa;
    }
}
