using QuanLyStudioCS.Models;
using QuanLyStudioCS.Repositories;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.UI.Controls;

public partial class GoiChupControl : UserControl
{
    private readonly GoiChupRepository _gcRepo = new();
    private List<GoiChup> _all = [];

    public GoiChupControl()
    {
        InitializeComponent();
        foreach (var b in new[] { btnAdd, btnDetail, btnEdit, btnDel, btnReload })
            UiTheme.StyleButton(b);

        UiTheme.StyleGrid(gridData);
        gridData.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaGoi", HeaderText = "Mã gói", FillWeight = 70 },
            new DataGridViewTextBoxColumn { Name = "TenGoi", HeaderText = "Tên gói chụp", FillWeight = 180 },
            new DataGridViewTextBoxColumn { Name = "GiaGoi", HeaderText = "Giá gói (VNĐ)", FillWeight = 110 },
            new DataGridViewTextBoxColumn { Name = "SoAnh", HeaderText = "Số ảnh chỉnh sửa", FillWeight = 100 },
            new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", FillWeight = 110 }
        );

        txtSearch.TextChanged += (_, _) => Render();
        btnAdd.Click += (_, _) => OpenDialog(null);
        btnDetail.Click += (_, _) => OpenDetailDialog();
        btnEdit.Click += (_, _) => { var g = GetSelected(); if (g is not null) OpenDialog(g); };
        btnDel.Click += (_, _) => DeleteOrDeactivate();
        btnReload.Click += (_, _) => LoadData();

        LoadData();
    }

    public void LoadData()
    {
        _all = _gcRepo.GetAll();
        Render();
    }

    private void Render()
    {
        string kw = txtSearch.Text.Trim();
        var list = string.IsNullOrEmpty(kw)
            ? _all
            : _all.Where(x =>
                x.MaGoi.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.TenGoi.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.TrangThai.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        gridData.Rows.Clear();
        foreach (var g in list)
            gridData.Rows.Add(g.MaGoi, g.TenGoi, FormatUtil.FormatVnd(g.GiaGoi), g.SoAnhChinhSua, g.TrangThai);
    }

    private GoiChup? GetSelected()
    {
        if (gridData.CurrentRow is null)
        {
            MessageBox.Show(this, "Vui lòng chọn một gói chụp trong bảng.", "Chưa chọn dòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
        string id = gridData.CurrentRow.Cells[0].Value?.ToString() ?? "";
        return _all.FirstOrDefault(x => string.Equals(x.MaGoi, id, StringComparison.OrdinalIgnoreCase));
    }

    private void OpenDetailDialog()
    {
        var g = GetSelected();
        if (g is null) return;
        bool used = _gcRepo.IsUsedInOrders(g.MaGoi);

        using var dlg = new Form
        {
            Text = $"Chi tiết gói chụp — {g.MaGoi}",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var tbl = UiTheme.CreateFormLayout(6);
        UiTheme.AddDetailRow(tbl, 0, "Mã gói chụp:", g.MaGoi);
        UiTheme.AddDetailRow(tbl, 1, "Tên gói dịch vụ:", g.TenGoi);
        UiTheme.AddDetailRow(tbl, 2, "Đơn giá niêm yết:", FormatUtil.FormatVnd(g.GiaGoi));
        UiTheme.AddDetailRow(tbl, 3, "Số ảnh chỉnh sửa:", $"{g.SoAnhChinhSua} ảnh");
        UiTheme.AddDetailRow(tbl, 4, "Trạng thái kinh doanh:", g.TrangThai);
        UiTheme.AddDetailRow(tbl, 5, "Phát sinh đơn hàng:", used ? "Đã có đơn hàng sử dụng" : "Chưa có đơn hàng nào");

        var btnClose = UiTheme.CreateButton("Đóng", UiTheme.Primary);
        btnClose.Click += (_, _) => dlg.DialogResult = DialogResult.OK;
        dlg.Controls.Add(tbl);
        dlg.Controls.Add(UiTheme.CreateDialogFooter(dlg, btnClose, "Thoát"));
        dlg.ShowDialog(this);
    }

    private void OpenDialog(GoiChup? editing)
    {
        bool isNew = editing is null;
        using var dlg = new Form
        {
            Text = isNew ? "Thêm gói chụp mới" : $"Cập nhật gói chụp — {editing!.MaGoi}",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White
        };

        var txtMa = new TextBox { Text = isNew ? UiTheme.NextCode("G", _all.Select(x => x.MaGoi)) : editing!.MaGoi, ReadOnly = !isNew };
        var txtTen = new TextBox { Text = isNew ? "" : editing!.TenGoi };
        var spnGia = new NumericUpDown { Minimum = 100_000, Maximum = 500_000_000, Increment = 100_000, Value = isNew ? 1_500_000 : editing!.GiaGoi, ThousandsSeparator = true };
        var spnAnh = new NumericUpDown { Minimum = 0, Maximum = 500, Value = isNew ? 15 : editing!.SoAnhChinhSua };
        var cboTT = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = new[] { "Đang kinh doanh", "Ngừng sử dụng" } };
        if (!isNew) cboTT.SelectedItem = editing!.TrangThai;

        var tbl = UiTheme.CreateFormLayout(5);
        UiTheme.AddFormRow(tbl, 0, "Mã gói chụp:", txtMa);
        UiTheme.AddFormRow(tbl, 1, "Tên gói chụp:", txtTen);
        UiTheme.AddFormRow(tbl, 2, "Giá gói (VNĐ):", spnGia);
        UiTheme.AddFormRow(tbl, 3, "Số ảnh chỉnh sửa:", spnAnh);
        UiTheme.AddFormRow(tbl, 4, "Trạng thái:", cboTT);

        var btnSave = UiTheme.CreateButton(isNew ? "Thêm gói chụp" : "Lưu thay đổi", UiTheme.Primary);
        btnSave.Click += (_, _) =>
        {
            try
            {
                var g = new GoiChup(txtMa.Text.Trim(), txtTen.Text.Trim(), (long)spnGia.Value, (int)spnAnh.Value,
                    cboTT.SelectedItem?.ToString() ?? "Đang kinh doanh");

                if (isNew) _gcRepo.Insert(g);
                else _gcRepo.Update(g);

                LoadData();
                MessageBox.Show(dlg, isNew ? "Thêm gói chụp thành công!" : "Cập nhật gói chụp thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dlg.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(dlg, ex.Message, "Không thể lưu gói chụp", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        dlg.Controls.Add(tbl);
        dlg.Controls.Add(UiTheme.CreateDialogFooter(dlg, btnSave));
        dlg.ShowDialog(this);
    }

    private void DeleteOrDeactivate()
    {
        var g = GetSelected();
        if (g is null) return;
        if (MessageBox.Show(this,
            $"Thực hiện xóa / ngừng sử dụng đối với gói '{g.TenGoi}' ({g.MaGoi})?\n(Nếu gói đã từng có đơn hàng, hệ thống sẽ tự động chuyển sang 'Ngừng sử dụng').",
            "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            string msg = _gcRepo.XoaHoacNgungSuDung(g.MaGoi);
            LoadData();
            MessageBox.Show(this, msg, "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
