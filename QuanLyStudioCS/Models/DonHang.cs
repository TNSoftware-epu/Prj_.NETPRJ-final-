namespace QuanLyStudioCS.Models;

public class DonHang
{
    public string MaDH { get; set; } = string.Empty;
    public string MaKH { get; set; } = string.Empty;
    public string MaPhong { get; set; } = string.Empty;
    public string MaGoi { get; set; } = string.Empty;
    public DateTime NgayChup { get; set; } = DateTime.Now;
    public long TongTien { get; set; }
    public long TienCoc { get; set; }
    public TrangThaiDonHang TrangThaiEnum { get; set; } = TrangThaiDonHang.ChoChup;

    public string TrangThai
    {
        get => TrangThaiEnum.ToLabel();
        set => TrangThaiEnum = TrangThaiDonHangExtensions.FromLabel(value);
    }

    public string TenKhachHang { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public string TenGoi { get; set; } = string.Empty;

    public DonHang() { }

    public DonHang(string maDH, string maKH, string maPhong, string maGoi,
                   DateTime ngayChup, long tongTien, long tienCoc, TrangThaiDonHang trangThai)
    {
        MaDH = maDH;
        MaKH = maKH;
        MaPhong = maPhong;
        MaGoi = maGoi;
        NgayChup = ngayChup;
        TongTien = tongTien;
        TienCoc = tienCoc;
        TrangThaiEnum = trangThai;
    }

    public DonHang(string maDH, string maKH, string maPhong, string maGoi,
                   DateTime ngayChup, long tongTien, long tienCoc, string trangThai)
        : this(maDH, maKH, maPhong, maGoi, ngayChup, tongTien, tienCoc,
               TrangThaiDonHangExtensions.FromLabel(trangThai))
    {
    }

    public override string ToString() =>
        string.IsNullOrEmpty(TenKhachHang) ? MaDH : $"{MaDH} - {TenKhachHang}";
}
