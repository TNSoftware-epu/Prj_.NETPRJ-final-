namespace QuanLyStudioCS.Models;

public class PhongConcept
{
    public string MaPhong { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public long GiaTheoGio { get; set; }
    public string TrangThai { get; set; } = "Sẵn sàng";

    public PhongConcept() { }

    public PhongConcept(string maPhong, string tenPhong, long giaTheoGio, string trangThai)
    {
        MaPhong = maPhong;
        TenPhong = tenPhong;
        GiaTheoGio = giaTheoGio;
        TrangThai = trangThai;
    }

    public override string ToString() => $"{MaPhong} - {TenPhong}";
}
