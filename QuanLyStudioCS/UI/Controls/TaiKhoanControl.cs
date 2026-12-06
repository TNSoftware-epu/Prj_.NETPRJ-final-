using QuanLyStudioCS.Models;
using QuanLyStudioCS.Repositories;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.UI.Controls;

public partial class TaiKhoanControl : UserControl
{
    private static readonly string[] Roles = ["QL Studio", "NV tư vấn", "Thợ chụp", "QL Thiết bị", "Kế toán"];

    private readonly TaiKhoanRepository _tkRepo = new();
    private readonly NhanVienRepository _nvRepo = new();
    private readonly AuditLogRepository _logRepo = new();

    private List<TaiKhoan> _allAccounts = [];
    private List<AuditLog> _allLogs = [];

    public TaiKhoanControl()
    {
        InitializeComponent();
        foreach (var b in new[] { btnAdd, btnEdit, btnRole, btnToggle, btnReset, btnRefresh, btnLogRefresh })
            UiTheme.StyleButton(b);

        UiTheme.StyleGrid(gridTaiKhoan);
        gridTaiKhoan.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaTK", HeaderText = "Mã TK", FillWeight = 70 },
            new DataGridViewTextBoxColumn { Name = "MaNV", HeaderText = "Mã NV", FillWeight = 70 },
            new DataGridViewTextBoxColumn { Name = "HoTenNV", HeaderText = "Họ tên NV", FillWeight = 140 },
            new DataGridViewTextBoxColumn { Name = "TenDangNhap", HeaderText = "Tên đăng nhập", FillWeight = 110 },
            new DataGridViewTextBoxColumn { Name = "VaiTro", HeaderText = "Vai trò", FillWeight = 100 },
            new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", FillWeight = 90 }
        );

        UiTheme.StyleGrid(gridLog);
        gridLog.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaLog", HeaderText = "Mã Log", FillWeight = 55 },
            new DataGridViewTextBoxColumn { Name = "TenDangNhap", HeaderText = "Tài khoản", FillWeight = 90 },
            new DataGridViewTextBoxColumn { Name = "HanhDong", HeaderText = "Hành động", FillWeight = 110 },
            new DataGridViewTextBoxColumn { Name = "ChiTiet", HeaderText = "Chi tiết", FillWeight = 200 },
            new DataGridViewTextBoxColumn { Name = "ThoiGian", HeaderText = "Thời gian", FillWeight = 110 }
        );

        txtSearch.TextChanged += (_, _) => RenderAccounts();
        txtLogSearch.TextChanged += (_, _) => RenderLogs();
        tabControl.SelectedIndexChanged += (_, _) => { if (tabControl.SelectedIndex == 1) LoadLogs(); };

        btnAdd.Click += (_, _) => OpenCreateDialog();
        btnEdit.Click += (_, _) => OpenUpdateDialog();
        btnRole.Click += (_, _) => OpenRoleDialog();
        btnToggle.Click += (_, _) => ToggleStatus();
        btnReset.Click += (_, _) => OpenResetPasswordDialog();
        btnRefresh.Click += (_, _) => { LoadAccounts(); LoadLogs(); };
        btnLogRefresh.Click += (_, _) => LoadLogs();

        LoadAccounts();
        LoadLogs();
    }

    public void LoadAccounts()
    {
        _allAccounts = _tkRepo.GetAll();
        RenderAccounts();
    }

    public void LoadLogs()
    {
        _allLogs = _logRepo.GetAll();
        RenderLogs();
    }

    private void RenderAccounts()
    {
        string kw = txtSearch.Text.Trim();
        var filtered = string.IsNullOrEmpty(kw)
            ? _allAccounts
            : _allAccounts.Where(t =>
                t.MaTK.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                t.HoTenNV.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                t.TenDangNhap.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                t.VaiTro.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        gridTaiKhoan.Rows.Clear();
        foreach (var tk in filtered)
            gridTaiKhoan.Rows.Add(tk.MaTK, tk.MaNV, tk.HoTenNV, tk.TenDangNhap, tk.VaiTro, tk.TrangThai);
    }

    private void RenderLogs()
    {
        string kw = txtLogSearch.Text.Trim();
        var filtered = string.IsNullOrEmpty(kw)
            ? _allLogs
            : _allLogs.Where(l =>
                l.TenDangNhap.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                l.HanhDong.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                l.ChiTiet.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        gridLog.Rows.Clear();
        foreach (var l in filtered)
            gridLog.Rows.Add(l.MaLog, l.TenDangNhap, l.HanhDong, l.ChiTiet, FormatUtil.FormatDateTime(l.ThoiGian));
    }

    private TaiKhoan? GetSelectedAccount()
    {
        if (gridTaiKhoan.CurrentRow is null)
        {
            MessageBox.Show(this, "Vui lòng chọn một tài khoản trong bảng.", "Chưa chọn dòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
        string maTK = gridTaiKhoan.CurrentRow.Cells[0].Value?.ToString() ?? "";
        return _allAccounts.FirstOrDefault(x => string.Equals(x.MaTK, maTK, StringComparison.OrdinalIgnoreCase));
    }

    private void OpenCreateDialog()
    {
        using var dlg = new Form
        {
            Text = "Tạo tài khoản nhân viên mới",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var txtMaTK = new TextBox { Text = UiTheme.NextCode("TK", _allAccounts.Select(x => x.MaTK)) };
        var cboNV = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = _nvRepo.GetAll() };
        var txtUser = new TextBox();
        var txtPass = new TextBox { UseSystemPasswordChar = true };
        var cboRole = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Roles.ToArray() };
        var cboStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = new[] { "Hoạt động", "Bị khóa" } };

        var tbl = UiTheme.CreateFormLayout(7);
        UiTheme.AddFormRow(tbl, 0, "Mã tài khoản:", txtMaTK);
        UiTheme.AddFormRow(tbl, 1, "Nhân viên:", cboNV);
        UiTheme.AddFormRow(tbl, 2, "Tên đăng nhập:", txtUser);
        UiTheme.AddFormRow(tbl, 3, "Mật khẩu:", txtPass);
        UiTheme.AddFormRow(tbl, 4, "Vai trò (RBAC):", cboRole);
        UiTheme.AddFormRow(tbl, 5, "Trạng thái:", cboStatus);

        var lblRule = new Label { Text = $"* {PasswordUtil.StrengthRuleMessage}", Font = UiTheme.FontSmall, ForeColor = UiTheme.MutedText, AutoSize = true };
        tbl.Controls.Add(lblRule, 0, 6);
        tbl.SetColumnSpan(lblRule, 2);

        var btnSave = UiTheme.CreateButton("Tạo tài khoản", UiTheme.Primary);
        btnSave.Click += (_, _) =>
        {
            if (cboNV.SelectedItem is not NhanVien nv) return;
            try
            {
                var tk = new TaiKhoan(txtMaTK.Text.Trim(), nv.MaNV, nv.HoTen, txtUser.Text.Trim(), "",
                    cboRole.SelectedItem?.ToString() ?? "NV tư vấn", cboStatus.SelectedItem?.ToString() ?? "Hoạt động");
                _tkRepo.TaoTaiKhoan(tk, txtPass.Text);
                LoadAccounts();
                LoadLogs();
                MessageBox.Show(dlg, "Tạo tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dlg.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(dlg, ex.Message, "Không thể tạo tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        dlg.Controls.Add(tbl);
        dlg.Controls.Add(UiTheme.CreateDialogFooter(dlg, btnSave));
        dlg.ShowDialog(this);
    }

    private void OpenUpdateDialog()
    {
        var tk = GetSelectedAccount();
        if (tk is null) return;

        using var dlg = new Form
        {
            Text = $"Cập nhật thông tin tài khoản — {tk.MaTK}",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var txtUser = new TextBox { Text = tk.TenDangNhap, ReadOnly = true };
        var cboRole = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Roles.ToArray() };
        cboRole.SelectedItem = tk.VaiTro;
        var cboStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = new[] { "Hoạt động", "Bị khóa" } };
        cboStatus.SelectedItem = tk.TrangThai;

        var tbl = UiTheme.CreateFormLayout(4);
        UiTheme.AddDetailRow(tbl, 0, "Nhân viên:", $"{tk.MaTK} - {tk.HoTenNV}");
        UiTheme.AddFormRow(tbl, 1, "Tên đăng nhập (cố định):", txtUser);
        UiTheme.AddFormRow(tbl, 2, "Vai trò (RBAC):", cboRole);
        UiTheme.AddFormRow(tbl, 3, "Trạng thái:", cboStatus);

        var btnSave = UiTheme.CreateButton("Lưu thay đổi", UiTheme.Primary);
        btnSave.Click += (_, _) =>
        {
            try
            {
                _tkRepo.CapNhatTaiKhoan(tk.MaTK, cboRole.SelectedItem?.ToString() ?? tk.VaiTro, cboStatus.SelectedItem?.ToString() ?? tk.TrangThai);
                LoadAccounts();
                LoadLogs();
                MessageBox.Show(dlg, "Cập nhật thông tin tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dlg.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(dlg, ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        dlg.Controls.Add(tbl);
        dlg.Controls.Add(UiTheme.CreateDialogFooter(dlg, btnSave));
        dlg.ShowDialog(this);
    }

    private void OpenRoleDialog()
    {
        var tk = GetSelectedAccount();
        if (tk is null) return;

        using var dlg = new Form
        {
            Text = "Cấp phát / Thu hồi quyền hạn (RBAC)",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var cboRole = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Roles.ToArray() };
        cboRole.SelectedItem = tk.VaiTro;

        var tbl = UiTheme.CreateFormLayout(2);
        UiTheme.AddDetailRow(tbl, 0, "Tài khoản:", $"{tk.MaTK} ({tk.TenDangNhap})");
        UiTheme.AddFormRow(tbl, 1, "Vai trò mới:", cboRole);

        var btnSave = UiTheme.CreateButton("Cập nhật quyền", UiTheme.Success);
        btnSave.Click += (_, _) =>
        {
            try
            {
                _tkRepo.CapNhatVaiTro(tk.MaTK, cboRole.SelectedItem?.ToString() ?? tk.VaiTro);
                LoadAccounts();
                LoadLogs();
                MessageBox.Show(dlg, "Cập nhật vai trò RBAC thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dlg.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(dlg, ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        dlg.Controls.Add(tbl);
        dlg.Controls.Add(UiTheme.CreateDialogFooter(dlg, btnSave));
        dlg.ShowDialog(this);
    }

    private void ToggleStatus()
    {
        var tk = GetSelectedAccount();
        if (tk is null) return;
        string next = string.Equals("Hoạt động", tk.TrangThai, StringComparison.OrdinalIgnoreCase) ? "Bị khóa" : "Hoạt động";
        if (MessageBox.Show(this, $"Chuyển trạng thái tài khoản '{tk.TenDangNhap}' sang '{next}'?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            _tkRepo.CapNhatTrangThai(tk.MaTK, next);
            LoadAccounts();
            LoadLogs();
            MessageBox.Show(this, $"Đã cập nhật trạng thái thành '{next}'.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenResetPasswordDialog()
    {
        var tk = GetSelectedAccount();
        if (tk is null) return;

        using var dlg = new Form
        {
            Text = $"Đặt lại mật khẩu — {tk.TenDangNhap}",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var txtP1 = new TextBox { UseSystemPasswordChar = true };
        var txtP2 = new TextBox { UseSystemPasswordChar = true };
        var tbl = UiTheme.CreateFormLayout(3);
        UiTheme.AddFormRow(tbl, 0, "Mật khẩu mới:", txtP1);
        UiTheme.AddFormRow(tbl, 1, "Nhập lại mật khẩu:", txtP2);
        var lblRule = new Label { Text = $"* {PasswordUtil.StrengthRuleMessage}", Font = UiTheme.FontSmall, ForeColor = UiTheme.MutedText, AutoSize = true };
        tbl.Controls.Add(lblRule, 0, 2);
        tbl.SetColumnSpan(lblRule, 2);

        var btnSave = UiTheme.CreateButton("Đặt lại mật khẩu", UiTheme.Danger);
        btnSave.Click += (_, _) =>
        {
            if (txtP1.Text != txtP2.Text)
            {
                MessageBox.Show(dlg, "Mật khẩu nhập lại không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _tkRepo.DatLaiMatKhau(tk.MaTK, txtP1.Text);
                LoadLogs();
                MessageBox.Show(dlg, $"Đặt lại mật khẩu cho '{tk.TenDangNhap}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dlg.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(dlg, ex.Message, "Mật khẩu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        dlg.Controls.Add(tbl);
        dlg.Controls.Add(UiTheme.CreateDialogFooter(dlg, btnSave));
        dlg.ShowDialog(this);
    }
}
