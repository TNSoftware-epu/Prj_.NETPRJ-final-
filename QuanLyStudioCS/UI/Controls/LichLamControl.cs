using System.Globalization;
using QuanLyStudioCS.Models;
using QuanLyStudioCS.Repositories;
using QuanLyStudioCS.UI.Dialogs;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.UI.Controls;

public partial class LichLamControl : UserControl
{
    private static readonly string[] CaLam = ["Ca sáng (08h-12h)", "Ca chiều (13h-17h)", "Ca tối (18h-21h)"];
    private static readonly string[] DoiCa = ["Không", "Chờ duyệt", "Đã duyệt", "Từ chối"];

    private readonly LichLamRepository _llRepo = new();
    private readonly NhanVienRepository _nvRepo = new();
    private readonly DonHangRepository _dhRepo = new();

    private List<LichLam> _currentList = [];

    public LichLamControl()
    {
        InitializeComponent();
        foreach (var b in new[] { btnFilter, btnClearFilter, btnAdd, btnEdit, btnDel, btnApprove, btnReject })
            UiTheme.StyleButton(b);

        UiTheme.StyleGrid(gridData);
        gridData.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaLich", HeaderText = "Mã lịch", FillWeight = 70 },
            new DataGridViewTextBoxColumn { Name = "MaNV", HeaderText = "Mã NV", FillWeight = 70 },
            new DataGridViewTextBoxColumn { Name = "HoTen", HeaderText = "Nhân viên", FillWeight = 140 },
            new DataGridViewTextBoxColumn { Name = "MaDH", HeaderText = "Mã ĐH", FillWeight = 75 },
            new DataGridViewTextBoxColumn { Name = "NgayLam", HeaderText = "Ngày làm", FillWeight = 95 },
            new DataGridViewTextBoxColumn { Name = "CaLam", HeaderText = "Ca làm", FillWeight = 120 },
            new DataGridViewTextBoxColumn { Name = "DoiCa", HeaderText = "Đổi ca", FillWeight = 90 }
        );

        ReloadFilterCombo();
        txtSearch.TextChanged += (_, _) => Render();
        btnFilter.Click += (_, _) => ApplyFilter();
        btnClearFilter.Click += (_, _) =>
        {
            cboFilterNV.SelectedIndex = 0;
            txtFilterDate.Clear();
            LoadData(null, null);
        };

        btnAdd.Click += (_, _) => OpenDialog(null);
        btnEdit.Click += (_, _) => { var ll = GetSelected(); if (ll is not null) OpenDialog(ll); };
        btnDel.Click += (_, _) => DeleteSelected();
        btnApprove.Click += (_, _) => ProcessDoiCa("Đã duyệt");
        btnReject.Click += (_, _) => ProcessDoiCa("Từ chối");

        LoadData(null, null);
    }

    private void ReloadFilterCombo()
    {
        cboFilterNV.Items.Clear();
        cboFilterNV.Items.Add("Tất cả nhân viên");
        foreach (var nv in _nvRepo.GetAll())
            cboFilterNV.Items.Add(nv);
        cboFilterNV.SelectedIndex = 0;
    }

    private void ApplyFilter()
    {
        string? maNV = (cboFilterNV.SelectedItem as NhanVien)?.MaNV;
        DateOnly? ngay = null;
        string dStr = txtFilterDate.Text.Trim();
        if (!string.IsNullOrEmpty(dStr))
        {
            if (!DateOnly.TryParseExact(dStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            {
                MessageBox.Show(this, "Ngày lọc phải theo định dạng YYYY-MM-DD (VD: 2026-05-15).", "Sai định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ngay = parsed;
        }
        LoadData(maNV, ngay);
    }

    public void LoadData(string? maNV, DateOnly? ngay)
    {
        _currentList = _llRepo.Filter(maNV, ngay);
        Render();
    }

    private void Render()
    {
        string kw = txtSearch.Text.Trim();
        var list = string.IsNullOrEmpty(kw)
            ? _currentList
            : _currentList.Where(x =>
                x.MaLich.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.HoTenNV.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.MaDH.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.CaLam.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        gridData.Rows.Clear();
        foreach (var ll in list)
            gridData.Rows.Add(ll.MaLich, ll.MaNV, ll.HoTenNV, ll.MaDH, FormatUtil.FormatDate(ll.NgayLam), ll.CaLam, ll.TrangThaiDoiCa);
    }

    private LichLam? GetSelected()
    {
        if (gridData.CurrentRow is null)
        {
            MessageBox.Show(this, "Vui lòng chọn một lịch làm trong bảng.", "Chưa chọn dòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
        string id = gridData.CurrentRow.Cells[0].Value?.ToString() ?? "";
        return _llRepo.GetAll().FirstOrDefault(x => string.Equals(x.MaLich, id, StringComparison.OrdinalIgnoreCase));
    }

    private void OpenDialog(LichLam? editing)
    {
        bool isNew = editing is null;
        using var dlg = new Form
        {
            Text = isNew ? "Thêm lịch làm nhân viên" : $"Sửa lịch làm — {editing!.MaLich}",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var nvList = _nvRepo.GetAll();
        var dhList = _dhRepo.GetAll();

        var txtMa = new TextBox { Text = isNew ? UiTheme.NextCode("LL", _llRepo.GetAll().Select(x => x.MaLich)) : editing!.MaLich, ReadOnly = !isNew };
        var cboNV = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = nvList };
        var cboDH = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = dhList };
        var dtpNgay = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = isNew ? DateTime.Today.AddDays(1) : editing!.NgayLam.ToDateTime(TimeOnly.MinValue) };
        var cboCa = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = CaLam.ToArray() };
        var cboDoiCa = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = DoiCa.ToArray() };

        if (!isNew)
        {
            cboNV.SelectedItem = nvList.FirstOrDefault(x => string.Equals(x.MaNV, editing!.MaNV, StringComparison.OrdinalIgnoreCase));
            cboDH.SelectedItem = dhList.FirstOrDefault(x => string.Equals(x.MaDH, editing!.MaDH, StringComparison.OrdinalIgnoreCase));
            cboCa.SelectedItem = editing!.CaLam;
            cboDoiCa.SelectedItem = editing!.TrangThaiDoiCa;
        }

        var tbl = UiTheme.CreateFormLayout(6);
        UiTheme.AddFormRow(tbl, 0, "Mã lịch làm:", txtMa);
        UiTheme.AddFormRow(tbl, 1, "Nhân viên:", cboNV);
        UiTheme.AddFormRow(tbl, 2, "Đơn hàng phụ trách:", cboDH);
        UiTheme.AddFormRow(tbl, 3, "Ngày làm:", dtpNgay);
        UiTheme.AddFormRow(tbl, 4, "Ca làm việc:", cboCa);
        UiTheme.AddFormRow(tbl, 5, "Trạng thái đổi ca:", cboDoiCa);

        var btnSave = UiTheme.CreateButton(isNew ? "Lưu lịch làm" : "Cập nhật", UiTheme.Primary);
        btnSave.Click += (_, _) =>
        {
            if (cboNV.SelectedItem is not NhanVien nv || cboDH.SelectedItem is not DonHang dh) return;
            try
            {
                var ll = new LichLam(txtMa.Text.Trim(), nv.MaNV, nv.HoTen, dh.MaDH,
                    DateOnly.FromDateTime(dtpNgay.Value),
                    cboCa.SelectedItem?.ToString() ?? CaLam[0],
                    cboDoiCa.SelectedItem?.ToString() ?? "Không");

                if (isNew) _llRepo.Insert(ll);
                else _llRepo.Update(ll);

                ApplyFilter();
                MessageBox.Show(dlg, isNew ? "Thêm lịch làm thành công!" : "Cập nhật lịch làm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dlg.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(dlg, ex.Message, "Không thể lưu lịch làm", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        dlg.Controls.Add(tbl);
        dlg.Controls.Add(UiTheme.CreateDialogFooter(dlg, btnSave));
        dlg.ShowDialog(this);
    }

    private void DeleteSelected()
    {
        var ll = GetSelected();
        if (ll is null) return;
        if (!PasswordConfirmDialog.Confirm(this, $"Xóa lịch làm: {ll.MaLich} ({ll.HoTenNV} — {FormatUtil.FormatDate(ll.NgayLam)} {ll.CaLam})"))
            return;

        try
        {
            _llRepo.Delete(ll.MaLich);
            ApplyFilter();
            MessageBox.Show(this, $"Đã xóa lịch làm '{ll.MaLich}' thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ProcessDoiCa(string trangThaiMoi)
    {
        var ll = GetSelected();
        if (ll is null) return;
        if (!string.Equals("Chờ duyệt", ll.TrangThaiDoiCa, StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, $"Chỉ có thể duyệt các lịch đang ở trạng thái 'Chờ duyệt' (hiện tại: '{ll.TrangThaiDoiCa}').", "Không có yêu cầu chờ duyệt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            _llRepo.DuyetDoiCa(ll.MaLich, trangThaiMoi);
            ApplyFilter();
            MessageBox.Show(this, $"Đã chuyển trạng thái đổi ca lịch '{ll.MaLich}' sang '{trangThaiMoi}'.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
