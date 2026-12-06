using QuanLyStudioCS.Models;
using QuanLyStudioCS.Repositories;

namespace QuanLyStudioCS.UI.Controls;

public partial class KhachHangControl : UserControl
{
    private readonly KhachHangRepository _khRepo = new();
    private readonly DonHangRepository _dhRepo = new();
    private readonly GoiChupRepository _gcRepo = new();
    private readonly PhongConceptRepository _pcRepo = new();

    private List<KhachHang> _all = [];

    public KhachHangControl()
    {
        InitializeComponent();
        foreach (var b in new[] { btnAdd, btnDetail, btnEdit, btnDel, btnReload })
            UiTheme.StyleButton(b);

        UiTheme.StyleGrid(gridData);
        gridData.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaKH", HeaderText = "Mã KH", FillWeight = 70 },
            new DataGridViewTextBoxColumn { Name = "HoTen", HeaderText = "Họ và tên", FillWeight = 140 },
            new DataGridViewTextBoxColumn { Name = "SDT", HeaderText = "Số điện thoại", FillWeight = 110 },
            new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "Email", FillWeight = 140 },
            new DataGridViewTextBoxColumn { Name = "DiaChi", HeaderText = "Địa chỉ", FillWeight = 160 }
        );

        txtSearch.TextChanged += (_, _) => Render();
        btnAdd.Click += (_, _) => OpenDialog(null);
        btnDetail.Click += (_, _) => OpenDetailDialog();
        btnEdit.Click += (_, _) => { var kh = GetSelected(); if (kh is not null) OpenDialog(kh); };
        btnDel.Click += (_, _) => DeleteSelected();
        btnReload.Click += (_, _) => LoadData();

        LoadData();
    }

    public void LoadData()
    {
        _all = _khRepo.GetAll();
        Render();
    }

    private void Render()
    {
        string kw = txtSearch.Text.Trim();
        var list = string.IsNullOrEmpty(kw)
            ? _all
            : _all.Where(x =>
                x.MaKH.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.HoTen.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.Sdt.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.Email.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        gridData.Rows.Clear();
        foreach (var kh in list)
            gridData.Rows.Add(kh.MaKH, kh.HoTen, kh.Sdt, kh.Email, kh.DiaChi);
    }

    private KhachHang? GetSelected()
    {
        if (gridData.CurrentRow is null)
        {
            MessageBox.Show(this, "Vui lòng chọn một khách hàng trong bảng.", "Chưa chọn dòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
        string id = gridData.CurrentRow.Cells[0].Value?.ToString() ?? "";
        return _all.FirstOrDefault(x => string.Equals(x.MaKH, id, StringComparison.OrdinalIgnoreCase));
    }

    private void OpenDetailDialog()
    {
        var kh = GetSelected();
        if (kh is null) return;
        int soDon = _dhRepo.GetAll().Count(d => string.Equals(d.MaKH, kh.MaKH, StringComparison.OrdinalIgnoreCase));

        using var dlg = new Form
        {
            Text = $"Chi tiết khách hàng — {kh.MaKH}",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var tbl = UiTheme.CreateFormLayout(6);
        UiTheme.AddDetailRow(tbl, 0, "Mã khách hàng:", kh.MaKH);
        UiTheme.AddDetailRow(tbl, 1, "Họ và tên:", kh.HoTen);
        UiTheme.AddDetailRow(tbl, 2, "Số điện thoại:", kh.Sdt);
        UiTheme.AddDetailRow(tbl, 3, "Email:", kh.Email);
        UiTheme.AddDetailRow(tbl, 4, "Địa chỉ:", kh.DiaChi);
        UiTheme.AddDetailRow(tbl, 5, "Số đơn hàng đã đặt:", $"{soDon} đơn");

        var btnClose = UiTheme.CreateButton("Đóng", UiTheme.Primary);
        btnClose.Click += (_, _) => dlg.DialogResult = DialogResult.OK;
        dlg.Controls.Add(tbl);
        dlg.Controls.Add(UiTheme.CreateDialogFooter(dlg, btnClose, "Thoát"));
        dlg.ShowDialog(this);
    }

    private void OpenDialog(KhachHang? editing)
    {
        bool isNew = editing is null;
        bool existingFound = false;

        using var dlg = new Form
        {
            Text = isNew ? "Thêm khách hàng mới" : "Cập nhật thông tin khách hàng",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var txtMa = new TextBox { Text = isNew ? UiTheme.NextCode("KH", _all.Select(x => x.MaKH)) : editing!.MaKH, ReadOnly = !isNew };
        var txtSdt = new TextBox { Text = isNew ? "" : editing!.Sdt, Width = 170 };
        var txtTen = new TextBox { Text = isNew ? "" : editing!.HoTen };
        var txtEmail = new TextBox { Text = isNew ? "" : editing!.Email };
        var txtDiaChi = new TextBox { Text = isNew ? "" : editing!.DiaChi };

        var sdtPanel = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0) };
        sdtPanel.Controls.Add(txtSdt);
        if (isNew)
        {
            var btnCheck = UiTheme.CreateButton("Kiểm tra SĐT", UiTheme.Warning);
            btnCheck.Click += (_, _) =>
            {
                var found = _khRepo.FindBySdt(txtSdt.Text.Trim());
                if (found is not null)
                {
                    existingFound = true;
                    txtMa.Text = found.MaKH;
                    txtMa.ReadOnly = true;
                    txtTen.Text = found.HoTen;
                    txtEmail.Text = found.Email;
                    txtDiaChi.Text = found.DiaChi;
                    MessageBox.Show(dlg, $"Đã tìm thấy khách hàng '{found.HoTen}' ({found.MaKH}).\nBạn có thể cập nhật và tích 'Tạo kèm đơn hàng ngay' bên dưới.",
                        "SĐT đã tồn tại", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    existingFound = false;
                    txtMa.ReadOnly = false;
                    MessageBox.Show(dlg, "Số điện thoại chưa có trong hệ thống. Bạn có thể tạo khách hàng mới.",
                        "Chưa tồn tại", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            sdtPanel.Controls.Add(btnCheck);
        }

        var chkOrder = new CheckBox { Text = "Tạo kèm đơn hàng ngay cho khách hàng này", AutoSize = true };
        var txtMaDH = new TextBox { Text = UiTheme.NextCode("DH", _dhRepo.GetAll().Select(x => x.MaDH)) };
        var cboGoi = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = _gcRepo.GetAll() };
        var cboPhong = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = _pcRepo.GetAll() };
        var dtpNgay = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm", Value = DateTime.Today.AddDays(1).AddHours(9) };
        var spnCoc = new NumericUpDown { Minimum = 0, Maximum = 500_000_000, Increment = 100_000, Value = 500_000, ThousandsSeparator = true };

        var orderBox = new GroupBox { Text = "Thông tin đơn hàng đi kèm", AutoSize = true, Visible = false, Dock = DockStyle.Fill };
        var orderTbl = UiTheme.CreateFormLayout(5);
        UiTheme.AddFormRow(orderTbl, 0, "Mã đơn hàng:", txtMaDH);
        UiTheme.AddFormRow(orderTbl, 1, "Gói chụp:", cboGoi);
        UiTheme.AddFormRow(orderTbl, 2, "Phòng Concept:", cboPhong);
        UiTheme.AddFormRow(orderTbl, 3, "Ngày chụp:", dtpNgay);
        UiTheme.AddFormRow(orderTbl, 4, "Tiền đặt cọc (VNĐ):", spnCoc);
        orderBox.Controls.Add(orderTbl);
        chkOrder.CheckedChanged += (_, _) => orderBox.Visible = chkOrder.Checked;

        var tbl = UiTheme.CreateFormLayout(isNew ? 7 : 5);
        UiTheme.AddFormRow(tbl, 0, "Mã khách hàng:", txtMa);
        UiTheme.AddFormRow(tbl, 1, "Số điện thoại:", sdtPanel);
        UiTheme.AddFormRow(tbl, 2, "Họ và tên:", txtTen);
        UiTheme.AddFormRow(tbl, 3, "Email:", txtEmail);
        UiTheme.AddFormRow(tbl, 4, "Địa chỉ:", txtDiaChi);
        if (isNew)
        {
            tbl.Controls.Add(chkOrder, 0, 5); tbl.SetColumnSpan(chkOrder, 2);
            tbl.Controls.Add(orderBox, 0, 6); tbl.SetColumnSpan(orderBox, 2);
        }

        var btnSave = UiTheme.CreateButton(isNew ? "Lưu thông tin" : "Lưu thay đổi", UiTheme.Primary);
        btnSave.Click += (_, _) =>
        {
            try
            {
                var kh = new KhachHang(txtMa.Text.Trim(), txtTen.Text.Trim(), txtSdt.Text.Trim(), txtEmail.Text.Trim(), txtDiaChi.Text.Trim());
                if (isNew && chkOrder.Checked)
                {
                    if (cboGoi.SelectedItem is not GoiChup gc || cboPhong.SelectedItem is not PhongConcept pc) return;
                    long coc = (long)spnCoc.Value;
                    var tt = coc > 0 ? TrangThaiDonHang.DaDatCoc : TrangThaiDonHang.ChoChup;
                    var dh = new DonHang(txtMaDH.Text.Trim(), kh.MaKH, pc.MaPhong, gc.MaGoi, dtpNgay.Value, gc.GiaGoi, coc, tt);
                    _khRepo.SaveWithOrder(kh, !existingFound, dh);
                }
                else if (isNew && !existingFound)
                {
                    _khRepo.Insert(kh);
                }
                else
                {
                    _khRepo.Update(kh);
                }

                LoadData();
                MessageBox.Show(dlg, "Lưu thông tin khách hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

    private void DeleteSelected()
    {
        var kh = GetSelected();
        if (kh is null) return;
        if (MessageBox.Show(this, $"Bạn có chắc chắn muốn xóa khách hàng '{kh.HoTen}' ({kh.MaKH})?", "Xác nhận xóa",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            _khRepo.Delete(kh.MaKH);
            LoadData();
            MessageBox.Show(this, "Đã xóa khách hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể xóa khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
