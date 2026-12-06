using QuanLyStudioCS.Models;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.Database;

/// <summary>
/// Kho dữ liệu mẫu trên bộ nhớ (In-Memory) phục vụ Chế độ Demo.
/// </summary>
public static class DemoDataStore
{
    public static readonly object SyncRoot = new();

    public static List<NhanVien> NhanViens { get; } = [];
    public static List<TaiKhoan> TaiKhoans { get; } = [];
    public static List<BienBan> BienBans { get; } = [];
    public static List<KhachHang> KhachHangs { get; } = [];
    public static List<PhongConcept> PhongConcepts { get; } = [];
    public static List<GoiChup> GoiChups { get; } = [];
    public static List<DonHang> DonHangs { get; } = [];
    public static List<LichLam> LichLams { get; } = [];
    public static List<AuditLog> AuditLogs { get; } = [];

    private static int _logSeq = 1;

    static DemoDataStore()
    {
        Reset();
    }

    public static void Reset()
    {
        lock (SyncRoot)
        {
            NhanViens.Clear();
            TaiKhoans.Clear();
            BienBans.Clear();
            KhachHangs.Clear();
            PhongConcepts.Clear();
            GoiChups.Clear();
            DonHangs.Clear();
            LichLams.Clear();
            AuditLogs.Clear();
            _logSeq = 1;

            NhanViens.AddRange([
                new NhanVien("NV01", "Nguyễn Hoàng Nam", "001095001234", "Quản lý Studio", "0912345678", 26, "Đang làm việc"),
                new NhanVien("NV02", "Trần Minh Anh", "001198002345", "NV tư vấn", "0987654321", 25, "Đang làm việc"),
                new NhanVien("NV03", "Lê Quốc Duy", "001097003456", "Thợ chụp chính", "0934567890", 24, "Đang làm việc"),
                new NhanVien("NV04", "Phạm Khánh Linh", "001199004567", "Kế toán", "0978123456", 26, "Đang làm việc"),
                new NhanVien("NV05", "Hoàng Anh Tuấn", "001096005678", "QL Thiết bị", "0965432198", 22, "Đang làm việc")
            ]);

            TaiKhoans.AddRange([
                new TaiKhoan("TK01", "NV01", "Nguyễn Hoàng Nam", "ql_studio", PasswordUtil.HashPassword("Studio@123"), "QL Studio", "Hoạt động"),
                new TaiKhoan("TK02", "NV02", "Trần Minh Anh", "tv_minhanh", PasswordUtil.HashPassword("Studio@123"), "NV tư vấn", "Hoạt động"),
                new TaiKhoan("TK03", "NV03", "Lê Quốc Duy", "photo_duy", PasswordUtil.HashPassword("Studio@123"), "Thợ chụp", "Hoạt động"),
                new TaiKhoan("TK04", "NV04", "Phạm Khánh Linh", "kt_linh", PasswordUtil.HashPassword("Studio@123"), "Kế toán", "Hoạt động"),
                new TaiKhoan("TK05", "NV05", "Hoàng Anh Tuấn", "tb_tuan", PasswordUtil.HashPassword("Studio@123"), "QL Thiết bị", "Bị khóa")
            ]);

            BienBans.AddRange([
                new BienBan("BB01", "NV03", "Lê Quốc Duy", "Làm vỡ chóa đèn Godox SL60W trong ca chụp chiều", 450_000, new DateOnly(2026, 4, 12)),
                new BienBan("BB02", "NV05", "Hoàng Anh Tuấn", "Bàn giao chậm phông nền trắng cho ca sáng", 0, new DateOnly(2026, 4, 18))
            ]);

            KhachHangs.AddRange([
                new KhachHang("KH01", "Phạm Thu Hà", "0901122334", "thuha@gmail.com", "Ba Đình, Hà Nội"),
                new KhachHang("KH02", "Đỗ Quang Huy", "0918877665", "quanghuy@gmail.com", "Cầu Giấy, Hà Nội"),
                new KhachHang("KH03", "Vũ Ngọc Diệp", "0983456789", "ngocdiep@gmail.com", "Đống Đa, Hà Nội"),
                new KhachHang("KH04", "Bùi Minh Chiến", "0945112299", "minhchien@gmail.com", "Thanh Xuân, Hà Nội")
            ]);

            PhongConcepts.AddRange([
                new PhongConcept("P01", "Phòng Minimalist Trắng", 450_000, "Sẵn sàng"),
                new PhongConcept("P02", "Phòng Vintage Cổ Điển", 600_000, "Sẵn sàng"),
                new PhongConcept("P03", "Phòng Hàn Quốc Pastel", 550_000, "Sẵn sàng")
            ]);

            GoiChups.AddRange([
                new GoiChup("G01", "Gói Kỷ Yếu Cá Nhân", 1_500_000, 15, "Đang kinh doanh"),
                new GoiChup("G02", "Gói Pre-Wedding Studio", 6_500_000, 40, "Đang kinh doanh"),
                new GoiChup("G03", "Gói Gia Đình Hạnh Phúc", 3_200_000, 25, "Đang kinh doanh"),
                new GoiChup("G04", "Gói Lookbook Thương Hiệu", 4_800_000, 30, "Đang kinh doanh")
            ]);

            DonHangs.AddRange([
                new DonHang("DH01", "KH01", "P01", "G01", new DateTime(2026, 5, 15, 9, 0, 0), 1_500_000, 500_000, TrangThaiDonHang.DaDatCoc),
                new DonHang("DH02", "KH02", "P02", "G02", new DateTime(2026, 5, 16, 14, 0, 0), 6_500_000, 2_000_000, TrangThaiDonHang.ChoChup),
                new DonHang("DH03", "KH03", "P03", "G03", new DateTime(2026, 5, 10, 8, 30, 0), 3_200_000, 3_200_000, TrangThaiDonHang.DaHoanTat)
            ]);

            LichLams.AddRange([
                new LichLam("LL01", "NV03", "Lê Quốc Duy", "DH01", new DateOnly(2026, 5, 15), "Ca sáng (08h-12h)", "Không"),
                new LichLam("LL02", "NV03", "Lê Quốc Duy", "DH02", new DateOnly(2026, 5, 16), "Ca chiều (13h-17h)", "Chờ duyệt"),
                new LichLam("LL03", "NV02", "Trần Minh Anh", "DH01", new DateOnly(2026, 5, 15), "Ca sáng (08h-12h)", "Không")
            ]);

            AuditLogs.Add(new AuditLog(NextLogId(), "ql_studio", "Khởi tạo hệ thống", "Tải dữ liệu mẫu Aura Media Studio (Chế độ Demo)", DateTime.Now));
        }
    }

    public static int NextLogId()
    {
        lock (SyncRoot)
        {
            return _logSeq++;
        }
    }

    public static string FindTenNhanVien(string maNV) =>
        NhanViens.FirstOrDefault(x => string.Equals(x.MaNV, maNV, StringComparison.OrdinalIgnoreCase))?.HoTen ?? maNV;

    public static string FindTenKhachHang(string maKH) =>
        KhachHangs.FirstOrDefault(x => string.Equals(x.MaKH, maKH, StringComparison.OrdinalIgnoreCase))?.HoTen ?? maKH;

    public static string FindTenPhong(string maPhong) =>
        PhongConcepts.FirstOrDefault(x => string.Equals(x.MaPhong, maPhong, StringComparison.OrdinalIgnoreCase))?.TenPhong ?? maPhong;

    public static string FindTenGoi(string maGoi) =>
        GoiChups.FirstOrDefault(x => string.Equals(x.MaGoi, maGoi, StringComparison.OrdinalIgnoreCase))?.TenGoi ?? maGoi;
}
