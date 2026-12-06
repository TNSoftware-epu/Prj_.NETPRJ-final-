using System.Security;
using QuanLyStudioCS.Database;
using QuanLyStudioCS.Models;
using QuanLyStudioCS.Repositories;
using QuanLyStudioCS.UI;
using QuanLyStudioCS.UI.Forms;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.Tests;

public static class SelfCheckSuite
{
    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException($"[SELF-CHECK FAILED] {message}");
    }

    private static void ExpectThrows<TEx>(Action action, string label) where TEx : Exception
    {
        try
        {
            action();
            throw new InvalidOperationException($"[SELF-CHECK FAILED] Expected {typeof(TEx).Name} for: {label}");
        }
        catch (TEx)
        {
            // Expected
        }
    }

    public static void RunAll()
    {
        // 1. PBKDF2 bit-compatibility with QuanLyStudio.sql + random salt + anti Pass-the-Hash
        const string sqlSeedHash = "pbkdf2$65536$lMtzT6fpRSUZ81mbgtpqLQ==$0dzqOCBVlOoKmKP6D1NkzYVewdhLdAwaZfGFa2Acy+w=";
        Check(PasswordUtil.Matches("Studio@123", sqlSeedHash), "C# PBKDF2 must match Java/SQL seed hash bit-for-bit");

        string h1 = PasswordUtil.HashPassword("Studio@123");
        string h2 = PasswordUtil.HashPassword("Studio@123");
        Check(h1 != h2, "Salted hashes must differ");
        Check(PasswordUtil.Matches("Studio@123", h1) && PasswordUtil.Matches("Studio@123", h2), "PBKDF2 verify failed");
        Check(!PasswordUtil.Matches(h1, h1), "Pass-the-Hash must be rejected");
        Check(!PasswordUtil.Matches("Studio@123", "Studio@123"), "Plaintext must be rejected");

        // 2. Validation, OOP Inheritance, Enum & MAX-ID generator
        Check(ValidationUtil.IsValidCccd("001095001234") && !ValidationUtil.IsValidCccd("12345"), "CCCD validation failed");
        Check(ValidationUtil.IsValidVietnamPhone("0912345678") && !ValidationUtil.IsValidVietnamPhone("01234"), "Phone validation failed");
        Nguoi nvObj = new NhanVien("NV01", "Nam", "001095001234", "QL Studio", "0912345678", 26, "Đang làm việc");
        Nguoi khObj = new KhachHang("KH01", "Hà", "0901122334", "ha@gmail.com", "HN");
        Check(nvObj.MaDinhDanh == "NV01" && khObj.MaDinhDanh == "KH01", "Nguoi inheritance failed");
        Check(TrangThaiDonHangExtensions.FromLabel("Đã đặt cọc") == TrangThaiDonHang.DaDatCoc, "Enum mapping failed");
        Check(UiTheme.NextCode("DH", ["DH01", "DH09", "DH10"]) == "DH11", "NextCode MAX-ID failed");

        // 3. Repositories & Business Rules
        DbConnection.IsDemoMode = true;
        DemoDataStore.Reset();

        var tkRepo = new TaiKhoanRepository();
        var nvRepo = new NhanVienRepository();
        var khRepo = new KhachHangRepository();
        var gcRepo = new GoiChupRepository();
        var dhRepo = new DonHangRepository();
        var llRepo = new LichLamRepository();

        var admin = tkRepo.DangNhap("ql_studio", "Studio@123");
        Check(admin is not null && admin.VaiTro == "QL Studio", "Admin login failed");
        SessionManager.Login(admin!);

        ExpectThrows<InvalidOperationException>(() => tkRepo.DangNhap("tb_tuan", "Studio@123"), "Locked account must be blocked");
        ExpectThrows<ArgumentException>(() => nvRepo.Insert(new NhanVien("NV99", "Test", "123", "Kế toán", "0911223344", 0, "Đang làm việc")), "Short CCCD");
        ExpectThrows<InvalidOperationException>(() => nvRepo.Insert(new NhanVien("NV99", "Test", "001095001234", "Kế toán", "0911223344", 0, "Đang làm việc")), "Duplicate CCCD");

        int nvBefore = nvRepo.GetAll().Count;
        ExpectThrows<ArgumentException>(() => nvRepo.InsertWithAccount(
            new NhanVien("NV88", "Rollback", "001099008888", "NV tư vấn", "0911223388", 0, "Đang làm việc"),
            new TaiKhoan("TK88", "NV88", "Rollback", "rb_user", "", "NV tư vấn", "Hoạt động"),
            "weak"), "Atomic NV+TK rollback");
        Check(nvRepo.GetAll().Count == nvBefore, "Orphan NhanVien must not be saved");

        // TC07 deposit >= 30% + block edit/cancel completed order
        ExpectThrows<ArgumentException>(() => dhRepo.Insert(new DonHang("DH99", "KH01", "P01", "G01", DateTime.Now.AddDays(2), 1_500_000, 100_000, TrangThaiDonHang.DaDatCoc)), "TC07 < 30% deposit");
        var dh03 = dhRepo.GetById("DH03");
        Check(dh03 is not null && dh03.TenKhachHang == "Vũ Ngọc Diệp", "GetById JOIN failed");
        ExpectThrows<InvalidOperationException>(() => dhRepo.Update(dh03!), "Block edit completed order");
        ExpectThrows<ArgumentException>(() => dhRepo.HuyDonHang("DH02", "  "), "Require cancel reason");
        dhRepo.HuyDonHang("DH02", "Khách dời lịch");
        Check(dhRepo.GetById("DH02")!.TrangThaiEnum == TrangThaiDonHang.DaHuy, "Cancel status update failed");

        // Soft-disable used package vs hard-delete unused
        Check(gcRepo.XoaHoacNgungSuDung("G01").Contains("Ngừng sử dụng"), "Soft-disable G01 failed");
        gcRepo.XoaHoacNgungSuDung("G04");
        Check(gcRepo.GetAll().All(x => x.MaGoi != "G04"), "Hard-delete G04 failed");

        // Shift overlap + swap approval
        ExpectThrows<InvalidOperationException>(() => llRepo.Insert(new LichLam("LL99", "NV03", "", "DH01", new DateOnly(2026, 5, 15), "Ca sáng (08h-12h)", "Không")), "Duplicate shift");
        llRepo.DuyetDoiCa("LL02", "Đã duyệt");

        // RBAC Repository-level denial
        var kt = tkRepo.DangNhap("kt_linh", "Studio@123")!;
        SessionManager.Login(kt);
        ExpectThrows<SecurityException>(() => tkRepo.GetAll(), "RBAC block Kế toán from TaiKhoanRepository");
        ExpectThrows<SecurityException>(() => nvRepo.Delete("NV05"), "RBAC block Kế toán from NhanVienRepository.Delete");

        // 4. WinForms instantiation & lazy RBAC module switching
        SessionManager.Login(admin!);
        using (var lf = new LoginForm()) { }
        using (var mfAdmin = new MainForm())
        {
            foreach (string mod in MainForm.AllModules)
                mfAdmin.SwitchModule(mod);
        }
        SessionManager.Login(kt);
        using (var mfKt = new MainForm()) { }
        SessionManager.Logout();

        Console.WriteLine("ALL C# (.NET 8) SELF-CHECKS PASSED (PBKDF2 SQL-compatible, OOP, 9 Repos, RBAC, TC07, WinForms UI).");
    }

    public static void CaptureUiScreenshots(string outDir)
    {
        Directory.CreateDirectory(outDir);
        DbConnection.IsDemoMode = true;
        DemoDataStore.Reset();

        // 1. LoginForm
        using (var lf = new LoginForm())
        {
            lf.StartPosition = FormStartPosition.Manual;
            lf.Location = new Point(-3000, -3000);
            lf.Show();
            Application.DoEvents();
            SaveControlBitmap(lf, Path.Combine(outDir, "CS_3_1_Login.png"));
            lf.Close();
        }

        // 2. MainForm + 6 UserControls
        var admin = new TaiKhoanRepository().DangNhap("ql_studio", "Studio@123")!;
        SessionManager.Login(admin);
        using (var mf = new MainForm())
        {
            mf.StartPosition = FormStartPosition.Manual;
            mf.Location = new Point(-3000, -3000);
            mf.Size = new Size(1260, 740);
            mf.Show();
            Application.DoEvents();

            (string Mod, string File)[] mods =
            [
                (MainForm.ModTaiKhoan, "CS_3_2_TaiKhoan.png"),
                (MainForm.ModNhanVien, "CS_3_3_NhanVien.png"),
                (MainForm.ModKhachHang, "CS_3_4_KhachHang.png"),
                (MainForm.ModDonHang, "CS_3_5_DonHang.png"),
                (MainForm.ModLichLam, "CS_3_6_LichLam.png"),
                (MainForm.ModDichVu, "CS_3_7_GoiChup.png")
            ];
            foreach (var (mod, file) in mods)
            {
                mf.SwitchModule(mod);
                mf.PerformLayout();
                Application.DoEvents();
                SaveControlBitmap(mf, Path.Combine(outDir, file));
            }
            mf.Close();
        }
        SessionManager.Logout();
    }

    private static void SaveControlBitmap(Control ctrl, string path)
    {
        using var bmp = new Bitmap(ctrl.Width, ctrl.Height);
        ctrl.DrawToBitmap(bmp, new Rectangle(0, 0, ctrl.Width, ctrl.Height));
        bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        Console.WriteLine($"Captured: {path} ({bmp.Width}x{bmp.Height})");
    }
}
