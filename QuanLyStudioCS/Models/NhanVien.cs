namespace QuanLyStudioCS.Models;

public class NhanVien : Nguoi
{
    public string MaNV
    {
        get => MaDinhDanh;
        set => MaDinhDanh = value;
    }

    public string Cccd { get; set; } = string.Empty;
    public string ChucVu { get; set; } = string.Empty;

    public string Sdt
    {
        get => SoDienThoai;
        set => SoDienThoai = value;
    }

    public int NgayCong { get; set; }
    public string TrangThai { get; set; } = "Đang làm việc";

    public NhanVien() { }

    public NhanVien(string maNV, string hoTen, string cccd, string chucVu, string sdt, int ngayCong, string trangThai)
        : base(maNV, hoTen, sdt)
    {
        Cccd = cccd;
        ChucVu = chucVu;
        NgayCong = ngayCong;
        TrangThai = trangThai;
    }

    public override string ToString() => $"{MaNV} - {HoTen}";
}
