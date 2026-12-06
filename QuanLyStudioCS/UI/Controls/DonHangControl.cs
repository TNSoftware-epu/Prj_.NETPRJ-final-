using QuanLyStudioCS.Models;
using QuanLyStudioCS.Repositories;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.UI.Controls;

public partial class DonHangControl : UserControl
{
    private readonly DonHangRepository _dhRepo = new();
    private readonly KhachHangRepository _khRepo = new();
    private readonly GoiChupRepository _gcRepo = new();
    private readonly PhongConceptRepository _pcRepo = new();

    private List<DonHang> _all = [];

    public DonHangControl()
    {
        InitializeComponent();
        foreach (var b in new[] { btnAdd, btnDetail, btnEdit, btnCancel, btnReload })
            UiTheme.StyleButton(b);

        UiTheme.StyleGrid(gridData);
        gridData.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaDH", HeaderText = "Mã ĐH", FillWeight = 65 },
            new DataGridViewTextBoxColumn { Name = "KhachHang", HeaderText = "Khách hàng", FillWeight = 120 },
            new DataGridViewTextBoxColumn { Name = "GoiChup", HeaderText = "Gói chụp", FillWeight = 135 },
            new DataGridViewTextBoxColumn { Name = "Phong", HeaderText = "Phòng Concept", FillWeight = 130 },
            new DataGridViewTextBoxColumn { Name = "NgayChup", HeaderText = "Ngày chụp", FillWeight = 110 },
            new DataGridViewTextBoxColumn { Name = "TongTien", HeaderText = "Tổng tiền", FillWeight = 95 },
            new DataGridViewTextBoxColumn { Name = "TienCoc", HeaderText = "Tiền cọc", FillWeight = 95 },
            new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", FillWeight = 95 }
        );

        txtSearch.TextChanged += (_, _) => Render();
        btnAdd.Click += (_, _) => OpenDialog(null);
        btnDetail.Click += (_, _) => OpenDetailDialog();
        btnEdit.Click += (_, _) =>
        {
            var dh = GetSelected();
            if (dh is null) return;
            if (dh.TrangThaiEnum == TrangThaiDonHang.DaHoanTat)
            {
                MessageBox.Show(this, $"Đơn hàng '{dh.MaDH}' đã ở trạng thái 'Đã hoàn tất' nên không được phép chỉnh sửa.", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenDialog(dh);
        };
        btnCancel.Click += (_, _) => CancelSelected();
        btnReload.Click += (_, _) => LoadData();

        LoadData();
    }

    public void LoadData()
    {
        _all = _dhRepo.GetAll();
        Render();
    }

    private void Render()
    {
        string kw = txtSearch.Text.Trim();
        var list = string.IsNullOrEmpty(kw)
            ? _all
            : _all.Where(x =>
                x.MaDH.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.TenKhachHang.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.TenGoi.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.TrangThai.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        gridData.Rows.Clear();
        foreach (var dh in list)
        {
            gridData.Rows.Add(
                dh.MaDH, dh.TenKhachHang, dh.TenGoi, dh.TenPhong,
                FormatUtil.FormatDateTime(dh.NgayChup),
                FormatUtil.FormatVnd(dh.TongTien),
                FormatUtil.FormatVnd(dh.TienCoc),
                dh.TrangThai);
        }
    }

    private DonHang? GetSelected()
    {
        if (gridData.CurrentRow is null)
        {
            MessageBox.Show(this, "Vui lòng chọn một đơn hàng trong bảng.", "Chưa chọn dòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
        string id = gridData.CurrentRow.Cells[0].Value?.ToString() ?? "";
        return _dhRepo.GetById(id);
    }

    private void OpenDetailDialog()
    {
        var dh = GetSelected();
        if (dh is null) return;

        using var dlg = new Form
        {
            Text = $"Chi tiết đơn hàng — {dh.MaDH}",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var tbl = UiTheme.CreateFormLayout(9);
        UiTheme.AddDetailRow(tbl, 0, "Mã đơn hàng:", dh.MaDH);
        UiTheme.AddDetailRow(tbl, 1, "Khách hàng:", $"{dh.MaKH} - {dh.TenKhachHang}");
        UiTheme.AddDetailRow(tbl, 2, "Gói dịch vụ:", $"{dh.MaGoi} - {dh.TenGoi}");
        UiTheme.AddDetailRow(tbl, 3, "Phòng Concept:", $"{dh.MaPhong} - {dh.TenPhong}");
        UiTheme.AddDetailRow(tbl, 4, "Ngày giờ chụp:", FormatUtil.FormatDateTime(dh.NgayChup));
        UiTheme.AddDetailRow(tbl, 5, "Tổng tiền:", FormatUtil.FormatVnd(dh.TongTien));
        UiTheme.AddDetailRow(tbl, 6, "Tiền đã đặt cọc:", FormatUtil.FormatVnd(dh.TienCoc));
        UiTheme.AddDetailRow(tbl, 7, "Còn phải thanh toán:", FormatUtil.FormatVnd(Math.Max(0, dh.TongTien - dh.TienCoc)));
        UiTheme.AddDetailRow(tbl, 8, "Trạng thái:", dh.TrangThai);

        var btnClose = UiTheme.CreateButton("Đóng", UiTheme.Primary);
        btnClose.Click += (_, _) => dlg.DialogResult = DialogResult.OK;
        dlg.Controls.Add(tbl);
        dlg.Controls.Add(UiTheme.CreateDialogFooter(dlg, btnClose, "Thoát"));
        dlg.ShowDialog(this);
    }

    private void OpenDialog(DonHang? editing)
    {
        bool isNew = editing is null;
        using var dlg = new Form
        {
            Text = isNew ? "Tạo đơn hàng mới" : $"Sửa đơn hàng — {editing!.MaDH}",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var khList = _khRepo.GetAll();
        var gcList = _gcRepo.GetAll();
        var pcList = _pcRepo.GetAll();

        var txtMa = new TextBox { Text = isNew ? UiTheme.NextCode("DH", _all.Select(x => x.MaDH)) : editing!.MaDH, ReadOnly = !isNew };
        var cboKH = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = khList };
        var cboGoi = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = gcList };
        var cboPhong = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = pcList };
        var dtpNgay = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "yyyy-MM-dd HH:mm",
            Value = isNew ? DateTime.Today.AddDays(1).AddHours(9) : editing!.NgayChup
        };
        long initTong = isNew ? (gcList.FirstOrDefault()?.GiaGoi ?? 1_500_000) : editing!.TongTien;
        var spnTong = new NumericUpDown { Minimum = 100_000, Maximum = 500_000_000, Increment = 100_000, Value = initTong, ThousandsSeparator = true };
        var spnCoc = new NumericUpDown { Minimum = 0, Maximum = 500_000_000, Increment = 100_000, Value = isNew ? 500_000 : editing!.TienCoc, ThousandsSeparator = true };
        var cboTT = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = TrangThaiDonHangExtensions.AllLabels() };

        if (!isNew)
        {
            cboKH.SelectedItem = khList.FirstOrDefault(x => string.Equals(x.MaKH, editing!.MaKH, StringComparison.OrdinalIgnoreCase));
            cboGoi.SelectedItem = gcList.FirstOrDefault(x => string.Equals(x.MaGoi, editing!.MaGoi, StringComparison.OrdinalIgnoreCase));
            cboPhong.SelectedItem = pcList.FirstOrDefault(x => string.Equals(x.MaPhong, editing!.MaPhong, StringComparison.OrdinalIgnoreCase));
            cboTT.SelectedItem = editing!.TrangThai;
        }
        else
        {
            cboTT.SelectedItem = "Đã đặt cọc";
        }

        cboGoi.SelectedIndexChanged += (_, _) =>
        {
            if (isNew && cboGoi.SelectedItem is GoiChup g)
                spnTong.Value = g.GiaGoi;
        };

        var tbl = UiTheme.CreateFormLayout(8);
        UiTheme.AddFormRow(tbl, 0, "Mã đơn hàng:", txtMa);
        UiTheme.AddFormRow(tbl, 1, "Khách hàng:", cboKH);
        UiTheme.AddFormRow(tbl, 2, "Gói chụp:", cboGoi);
        UiTheme.AddFormRow(tbl, 3, "Phòng Concept:", cboPhong);
        UiTheme.AddFormRow(tbl, 4, "Ngày chụp:", dtpNgay);
        UiTheme.AddFormRow(tbl, 5, "Tổng tiền (VNĐ):", spnTong);
        UiTheme.AddFormRow(tbl, 6, "Tiền đặt cọc (>=30% khi đặt cọc):", spnCoc);
        UiTheme.AddFormRow(tbl, 7, "Trạng thái:", cboTT);

        var btnSave = UiTheme.CreateButton(isNew ? "Tạo đơn hàng" : "Lưu thay đổi", UiTheme.Primary);
        btnSave.Click += (_, _) =>
        {
            if (cboKH.SelectedItem is not KhachHang kh || cboGoi.SelectedItem is not GoiChup gc || cboPhong.SelectedItem is not PhongConcept pc) return;
            try
            {
                var dh = new DonHang(
                    txtMa.Text.Trim(), kh.MaKH, pc.MaPhong, gc.MaGoi,
                    dtpNgay.Value, (long)spnTong.Value, (long)spnCoc.Value,
                    cboTT.SelectedItem?.ToString() ?? "Chờ chụp");

                if (isNew) _dhRepo.Insert(dh);
                else _dhRepo.Update(dh);

                LoadData();
                MessageBox.Show(dlg, isNew ? "Tạo đơn hàng thành công!" : "Cập nhật đơn hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dlg.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(dlg, ex.Message, "Không thể lưu đơn hàng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        dlg.Controls.Add(tbl);
        dlg.Controls.Add(UiTheme.CreateDialogFooter(dlg, btnSave));
        dlg.ShowDialog(this);
    }

    private void CancelSelected()
    {
        var dh = GetSelected();
        if (dh is null) return;
        if (dh.TrangThaiEnum is TrangThaiDonHang.DaHoanTat or TrangThaiDonHang.DangChup or TrangThaiDonHang.DaHuy)
        {
            MessageBox.Show(this, $"Không được phép hủy đơn hàng '{dh.MaDH}' đang ở trạng thái '{dh.TrangThai}'.", "Không thể hủy đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        using var dlg = new Form
        {
            Text = $"Xác nhận hủy đơn hàng — {dh.MaDH}",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var txtLyDo = new TextBox { Multiline = true, Height = 64 };
        var tbl = UiTheme.CreateFormLayout(2);
        UiTheme.AddDetailRow(tbl, 0, "Đơn hàng cần hủy:", $"{dh.MaDH} — {dh.TenKhachHang}");
        UiTheme.AddFormRow(tbl, 1, "Lý do hủy đơn (*):", txtLyDo);

        var btnConfirm = UiTheme.CreateButton("Xác nhận hủy đơn", UiTheme.Danger);
        btnConfirm.Click += (_, _) =>
        {
            try
            {
                string msg = _dhRepo.HuyDonHang(dh.MaDH, txtLyDo.Text);
                LoadData();
                MessageBox.Show(dlg, msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dlg.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(dlg, ex.Message, "Không thể hủy đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        dlg.Controls.Add(tbl);
        dlg.Controls.Add(UiTheme.CreateDialogFooter(dlg, btnConfirm, "Đóng"));
        dlg.ShowDialog(this);
    }
}
