using System.Text;
using QuanLyStudioCS.Models;
using QuanLyStudioCS.Repositories;
using QuanLyStudioCS.UI.Dialogs;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.UI.Controls;

public partial class NhanVienControl : UserControl
{
    private static readonly string[] ChucVu = ["Quản lý Studio", "NV tư vấn", "Thợ chụp chính", "Thợ phụ / Stylist", "Kế toán", "QL Thiết bị"];
    private static readonly string[] Roles = ["QL Studio", "NV tư vấn", "Thợ chụp", "QL Thiết bị", "Kế toán"];

    private readonly NhanVienRepository _nvRepo = new();
    private readonly TaiKhoanRepository _tkRepo = new();
    private readonly BienBanRepository _bbRepo = new();

    private List<NhanVien> _allNV = [];
    private List<BienBan> _allBB = [];

    public NhanVienControl()
    {
        InitializeComponent();
        foreach (var b in new[] { btnAdd, btnEdit, btnDel, btnCsv, btnReload, btnAddBB, btnDelBB })
            UiTheme.StyleButton(b);

        UiTheme.StyleGrid(gridNV);
        gridNV.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaNV", HeaderText = "Mã NV", FillWeight = 65 },
            new DataGridViewTextBoxColumn { Name = "HoTen", HeaderText = "Họ tên", FillWeight = 135 },
            new DataGridViewTextBoxColumn { Name = "CCCD", HeaderText = "CCCD", FillWeight = 105 },
            new DataGridViewTextBoxColumn { Name = "ChucVu", HeaderText = "Chức vụ", FillWeight = 105 },
            new DataGridViewTextBoxColumn { Name = "SDT", HeaderText = "SĐT", FillWeight = 95 },
            new DataGridViewTextBoxColumn { Name = "NgayCong", HeaderText = "Ngày công", FillWeight = 70 },
            new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", FillWeight = 95 }
        );

        UiTheme.StyleGrid(gridBB);
        gridBB.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaBB", HeaderText = "Mã BB", FillWeight = 65 },
            new DataGridViewTextBoxColumn { Name = "MaNV", HeaderText = "Mã NV", FillWeight = 65 },
            new DataGridViewTextBoxColumn { Name = "HoTen", HeaderText = "Họ tên NV", FillWeight = 120 },
            new DataGridViewTextBoxColumn { Name = "NoiDung", HeaderText = "Nội dung sự vụ", FillWeight = 200 },
            new DataGridViewTextBoxColumn { Name = "ChiPhi", HeaderText = "Chi phí bồi thường", FillWeight = 110 },
            new DataGridViewTextBoxColumn { Name = "NgayLap", HeaderText = "Ngày lập", FillWeight = 90 }
        );

        txtNvSearch.TextChanged += (_, _) => RenderNV();
        txtBbSearch.TextChanged += (_, _) => RenderBB();

        btnAdd.Click += (_, _) => OpenNhanVienDialog(null);
        btnEdit.Click += (_, _) => { var nv = GetSelectedNV(); if (nv is not null) OpenNhanVienDialog(nv); };
        btnDel.Click += (_, _) => DeleteSelectedNV();
        btnCsv.Click += (_, _) => ExportCsv();
        btnReload.Click += (_, _) => RefreshAll();
        btnAddBB.Click += (_, _) => OpenBienBanDialog();
        btnDelBB.Click += (_, _) => DeleteSelectedBB();

        RefreshAll();
    }

    public void RefreshAll()
    {
        _allNV = _nvRepo.GetAll();
        _allBB = _bbRepo.GetAll();
        RenderNV();
        RenderBB();

        var st = _nvRepo.ThongKeNhanVien();
        lblStatTongNV.Text = st["tongNhanVien"].ToString();
        lblStatDangLam.Text = st["dangLamViec"].ToString();
        lblStatNgayCong.Text = st["tongNgayCong"].ToString();
        lblStatBienBan.Text = st["tongBienBan"].ToString();
        lblStatBoiThuong.Text = FormatUtil.FormatVnd(st["tongBoiThuong"]);
    }

    private void RenderNV()
    {
        string kw = txtNvSearch.Text.Trim();
        var list = string.IsNullOrEmpty(kw)
            ? _allNV
            : _allNV.Where(x =>
                x.MaNV.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.HoTen.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.Cccd.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.Sdt.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        gridNV.Rows.Clear();
        foreach (var nv in list)
            gridNV.Rows.Add(nv.MaNV, nv.HoTen, nv.Cccd, nv.ChucVu, nv.Sdt, nv.NgayCong, nv.TrangThai);
    }

    private void RenderBB()
    {
        string kw = txtBbSearch.Text.Trim();
        var list = string.IsNullOrEmpty(kw)
            ? _allBB
            : _allBB.Where(x =>
                x.MaBienBan.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.HoTenNV.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.NoiDungSuVu.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        gridBB.Rows.Clear();
        foreach (var bb in list)
            gridBB.Rows.Add(bb.MaBienBan, bb.MaNV, bb.HoTenNV, bb.NoiDungSuVu, FormatUtil.FormatVnd(bb.ChiPhiBoiThuong), FormatUtil.FormatDate(bb.NgayLap));
    }

    private NhanVien? GetSelectedNV()
    {
        if (gridNV.CurrentRow is null)
        {
            MessageBox.Show(this, "Vui lòng chọn một nhân viên trong bảng.", "Chưa chọn dòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
        string id = gridNV.CurrentRow.Cells[0].Value?.ToString() ?? "";
        return _allNV.FirstOrDefault(x => string.Equals(x.MaNV, id, StringComparison.OrdinalIgnoreCase));
    }

    private void OpenNhanVienDialog(NhanVien? editing)
    {
        bool isNew = editing is null;
        using var dlg = new Form
        {
            Text = isNew ? "Thêm nhân viên mới" : "Cập nhật thông tin nhân viên",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var txtMa = new TextBox { Text = isNew ? UiTheme.NextCode("NV", _allNV.Select(x => x.MaNV)) : editing!.MaNV, ReadOnly = !isNew };
        var txtTen = new TextBox { Text = isNew ? "" : editing!.HoTen };
        var txtCccd = new TextBox { Text = isNew ? "" : editing!.Cccd };
        var cboChucVu = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = ChucVu.ToArray() };
        if (!isNew) cboChucVu.SelectedItem = editing!.ChucVu;
        var txtSdt = new TextBox { Text = isNew ? "" : editing!.Sdt };
        var spnCong = new NumericUpDown { Minimum = 0, Maximum = 31, Value = isNew ? 0 : editing!.NgayCong };
        var cboTrangThai = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = new[] { "Đang làm việc", "Tạm nghỉ", "Đã nghỉ việc" } };
        if (!isNew) cboTrangThai.SelectedItem = editing!.TrangThai;

        var chkAcc = new CheckBox { Text = "Tạo kèm tài khoản đăng nhập cho nhân viên này", AutoSize = true };
        string nextTk = SessionManager.CurrentRole == "QL Studio"
            ? UiTheme.NextCode("TK", _tkRepo.GetAll().Select(x => x.MaTK))
            : "TK06";
        var txtMaTK = new TextBox { Text = nextTk };
        var txtUser = new TextBox();
        var txtPass = new TextBox { UseSystemPasswordChar = true };
        var cboRole = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Roles.ToArray() };

        var accBox = new GroupBox { Text = "Thông tin tài khoản đi kèm", AutoSize = true, Visible = false, Dock = DockStyle.Fill };
        var accTbl = UiTheme.CreateFormLayout(4);
        UiTheme.AddFormRow(accTbl, 0, "Mã TK:", txtMaTK);
        UiTheme.AddFormRow(accTbl, 1, "Tên đăng nhập:", txtUser);
        UiTheme.AddFormRow(accTbl, 2, "Mật khẩu:", txtPass);
        UiTheme.AddFormRow(accTbl, 3, "Vai trò:", cboRole);
        accBox.Controls.Add(accTbl);
        chkAcc.CheckedChanged += (_, _) => accBox.Visible = chkAcc.Checked;

        var tbl = UiTheme.CreateFormLayout(isNew ? 9 : 7);
        UiTheme.AddFormRow(tbl, 0, "Mã nhân viên:", txtMa);
        UiTheme.AddFormRow(tbl, 1, "Họ tên:", txtTen);
        UiTheme.AddFormRow(tbl, 2, "Số CCCD (12 số):", txtCccd);
        UiTheme.AddFormRow(tbl, 3, "Chức vụ:", cboChucVu);
        UiTheme.AddFormRow(tbl, 4, "Số điện thoại:", txtSdt);
        UiTheme.AddFormRow(tbl, 5, "Ngày công:", spnCong);
        UiTheme.AddFormRow(tbl, 6, "Trạng thái:", cboTrangThai);
        if (isNew)
        {
            tbl.Controls.Add(chkAcc, 0, 7); tbl.SetColumnSpan(chkAcc, 2);
            tbl.Controls.Add(accBox, 0, 8); tbl.SetColumnSpan(accBox, 2);
        }

        var btnSave = UiTheme.CreateButton(isNew ? "Lưu nhân viên" : "Cập nhật", UiTheme.Primary);
        btnSave.Click += (_, _) =>
        {
            try
            {
                var nv = new NhanVien(
                    txtMa.Text.Trim(), txtTen.Text.Trim(), txtCccd.Text.Trim(),
                    cboChucVu.SelectedItem?.ToString() ?? "NV tư vấn",
                    txtSdt.Text.Trim(), (int)spnCong.Value,
                    cboTrangThai.SelectedItem?.ToString() ?? "Đang làm việc");

                if (isNew)
                {
                    if (chkAcc.Checked)
                    {
                        var tk = new TaiKhoan(txtMaTK.Text.Trim(), nv.MaNV, nv.HoTen, txtUser.Text.Trim(), "",
                            cboRole.SelectedItem?.ToString() ?? "NV tư vấn", "Hoạt động");
                        _nvRepo.InsertWithAccount(nv, tk, txtPass.Text);
                    }
                    else
                    {
                        _nvRepo.Insert(nv);
                    }
                }
                else
                {
                    _nvRepo.Update(nv);
                }

                RefreshAll();
                MessageBox.Show(dlg, isNew ? "Thêm nhân viên thành công!" : "Cập nhật nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dlg.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(dlg, ex.Message, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        dlg.Controls.Add(tbl);
        dlg.Controls.Add(UiTheme.CreateDialogFooter(dlg, btnSave));
        dlg.ShowDialog(this);
    }

    private void DeleteSelectedNV()
    {
        var nv = GetSelectedNV();
        if (nv is null) return;
        if (!PasswordConfirmDialog.Confirm(this, $"Xóa hồ sơ nhân viên: {nv.MaNV} - {nv.HoTen}")) return;

        try
        {
            _nvRepo.Delete(nv.MaNV);
            RefreshAll();
            MessageBox.Show(this, $"Đã xóa nhân viên '{nv.HoTen}' thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể xóa nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportCsv()
    {
        using var sfd = new SaveFileDialog
        {
            Title = "Lưu báo cáo thống kê nhân viên (CSV UTF-8 BOM)",
            Filter = "CSV UTF-8 (*.csv)|*.csv",
            FileName = $"ThongKeNhanVien_{DateOnly.FromDateTime(DateTime.Today):yyyy-MM-dd}.csv"
        };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var utf8Bom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
            using var sw = new StreamWriter(sfd.FileName, false, utf8Bom);
            sw.WriteLine("MaNV,HoTen,CCCD,ChucVu,SDT,NgayCong,TrangThai,SoBienBan,TongBoiThuong");
            foreach (var nv in _allNV)
            {
                long soBB = _allBB.Count(b => string.Equals(b.MaNV, nv.MaNV, StringComparison.OrdinalIgnoreCase));
                long tongBT = _allBB.Where(b => string.Equals(b.MaNV, nv.MaNV, StringComparison.OrdinalIgnoreCase)).Sum(b => b.ChiPhiBoiThuong);
                sw.WriteLine($"\"{nv.MaNV}\",\"{nv.HoTen}\",\"{nv.Cccd}\",\"{nv.ChucVu}\",\"{nv.Sdt}\",{nv.NgayCong},\"{nv.TrangThai}\",{soBB},{tongBT}");
            }
            MessageBox.Show(this, $"Đã xuất báo cáo thống kê thành công:\n{sfd.FileName}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Lỗi khi xuất CSV: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenBienBanDialog()
    {
        using var dlg = new Form
        {
            Text = "Lập biên bản sự vụ nhân viên",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var txtMa = new TextBox { Text = UiTheme.NextCode("BB", _allBB.Select(x => x.MaBienBan)) };
        var cboNV = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = _allNV.ToArray() };
        var txtNoiDung = new TextBox { Multiline = true, Height = 64 };
        var spnPhi = new NumericUpDown { Minimum = 0, Maximum = 100_000_000, Increment = 50_000, ThousandsSeparator = true };
        var dtpNgay = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today };

        var tbl = UiTheme.CreateFormLayout(5);
        UiTheme.AddFormRow(tbl, 0, "Mã biên bản:", txtMa);
        UiTheme.AddFormRow(tbl, 1, "Nhân viên liên quan:", cboNV);
        UiTheme.AddFormRow(tbl, 2, "Nội dung sự vụ:", txtNoiDung);
        UiTheme.AddFormRow(tbl, 3, "Chi phí bồi thường (VNĐ):", spnPhi);
        UiTheme.AddFormRow(tbl, 4, "Ngày lập:", dtpNgay);

        var btnSave = UiTheme.CreateButton("Lưu biên bản", UiTheme.Primary);
        btnSave.Click += (_, _) =>
        {
            if (cboNV.SelectedItem is not NhanVien nv) return;
            try
            {
                _bbRepo.Insert(new BienBan(txtMa.Text.Trim(), nv.MaNV, nv.HoTen, txtNoiDung.Text.Trim(),
                    (long)spnPhi.Value, DateOnly.FromDateTime(dtpNgay.Value)));
                RefreshAll();
                MessageBox.Show(dlg, "Lập biên bản sự vụ thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dlg.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(dlg, ex.Message, "Không thể lưu biên bản", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        dlg.Controls.Add(tbl);
        dlg.Controls.Add(UiTheme.CreateDialogFooter(dlg, btnSave));
        dlg.ShowDialog(this);
    }

    private void DeleteSelectedBB()
    {
        if (gridBB.CurrentRow is null)
        {
            MessageBox.Show(this, "Vui lòng chọn một biên bản để xóa.", "Chưa chọn dòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string maBB = gridBB.CurrentRow.Cells[0].Value?.ToString() ?? "";
        if (MessageBox.Show(this, $"Xóa biên bản '{maBB}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _bbRepo.Delete(maBB);
            RefreshAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể xóa biên bản", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
