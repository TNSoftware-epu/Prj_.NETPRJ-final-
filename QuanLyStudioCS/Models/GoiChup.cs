using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.Models;

public class GoiChup
{
    public string MaGoi { get; set; } = string.Empty;
    public string TenGoi { get; set; } = string.Empty;
    public long GiaGoi { get; set; }
    public int SoAnhChinhSua { get; set; }
    public string TrangThai { get; set; } = "Đang kinh doanh";

    public GoiChup() { }

    public GoiChup(string maGoi, string tenGoi, long giaGoi, int soAnhChinhSua, string trangThai)
    {
        MaGoi = maGoi;
        TenGoi = tenGoi;
        GiaGoi = giaGoi;
        SoAnhChinhSua = soAnhChinhSua;
        TrangThai = trangThai;
    }

    public override string ToString() => $"{MaGoi} - {TenGoi} ({FormatUtil.FormatVnd(GiaGoi)})";
}
