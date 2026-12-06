using QuanLyStudioCS.Database;
using QuanLyStudioCS.Repositories;
using QuanLyStudioCS.UI.Controls;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.UI.Forms;

public partial class MainForm : Form
{
    public const string ModTaiKhoan = "Quản lý Tài khoản";
    public const string ModNhanVien = "Quản lý Nhân viên";
    public const string ModKhachHang = "Quản lý Khách hàng";
    public const string ModDonHang = "Quản lý Đơn hàng";
    public const string ModLichLam = "Quản lý Lịch làm";
    public const string ModDichVu = "Quản lý Dịch vụ (Gói chụp)";

    public static readonly string[] AllModules =
    [
        ModTaiKhoan, ModNhanVien, ModKhachHang, ModDonHang, ModLichLam, ModDichVu
    ];

    private static readonly Dictionary<string, HashSet<string>> Rbac = new(StringComparer.OrdinalIgnoreCase)
    {
        ["QL Studio"] = [.. AllModules],
        ["NV tư vấn"] = [ModKhachHang, ModDonHang, ModLichLam, ModDichVu],
        ["Thợ chụp"] = [ModLichLam, ModDonHang],
        ["QL Thiết bị"] = [ModLichLam, ModNhanVien],
        ["Kế toán"] = [ModDonHang, ModDichVu]
    };

    private readonly Dictionary<string, Button> _navButtons = new();
    private readonly Dictionary<string, UserControl> _loadedControls = new();
    private readonly AuditLogRepository _auditLog = new();

    public MainForm()
    {
        InitializeComponent();
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.Cursor = Cursors.Hand;

        var user = SessionManager.CurrentUser;
        string role = user?.VaiTro ?? "QL Studio";
        string fullName = user?.HoTenNV ?? "Quản trị viên";
        string modeText = DbConnection.IsDemoMode ? "Chế độ Demo" : "SQL Server";
        lblName.Text = fullName;
        lblRole.Text = $"Vai trò: {role}  •  {modeText}";

        var allowed = GetAllowedModules(role);
        string? firstAllowed = null;
        foreach (string mod in AllModules)
        {
            if (!allowed.Contains(mod))
                continue;

            firstAllowed ??= mod;
            var btn = CreateSidebarButton(mod);
            string captured = mod;
            btn.Click += (_, _) => SwitchModule(captured);
            _navButtons[mod] = btn;
            pnlNavList.Controls.Add(btn);
        }

        if (firstAllowed is not null)
            SwitchModule(firstAllowed);
    }

    public static IReadOnlySet<string> GetAllowedModules(string role) =>
        Rbac.TryGetValue(role, out var set) ? set : new HashSet<string>();

    public void SwitchModule(string moduleName)
    {
        if (!_loadedControls.TryGetValue(moduleName, out var ctrl))
        {
            ctrl = CreateModuleControl(moduleName);
            ctrl.Dock = DockStyle.Fill;
            _loadedControls[moduleName] = ctrl;
            pnlContent.Controls.Add(ctrl);
        }

        foreach (Control c in pnlContent.Controls)
            c.Visible = ReferenceEquals(c, ctrl);
        ctrl.BringToFront();
        foreach (var (mod, btn) in _navButtons)
            btn.BackColor = mod == moduleName ? UiTheme.SidebarActive : UiTheme.SidebarBg;
    }

    private static UserControl CreateModuleControl(string mod) => mod switch
    {
        ModTaiKhoan => new TaiKhoanControl(),
        ModNhanVien => new NhanVienControl(),
        ModKhachHang => new KhachHangControl(),
        ModDonHang => new DonHangControl(),
        ModLichLam => new LichLamControl(),
        ModDichVu => new GoiChupControl(),
        _ => new UserControl()
    };

    private static Button CreateSidebarButton(string text)
    {
        var btn = new Button
        {
            Text = $"  {text}",
            Width = 240,
            Height = 40,
            TextAlign = ContentAlignment.MiddleLeft,
            FlatStyle = FlatStyle.Flat,
            BackColor = UiTheme.SidebarBg,
            ForeColor = Color.White,
            Font = UiTheme.FontBold,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 0, 6)
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private void BtnLogout_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show(this, "Bạn có muốn đăng xuất khỏi hệ thống?", "Xác nhận đăng xuất",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }
        _auditLog.GhiLog(SessionManager.CurrentUsername, "Đăng xuất", "Đăng xuất khỏi hệ thống");
        SessionManager.Logout();
        Close();
    }
}
