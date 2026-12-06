#nullable enable
namespace QuanLyStudioCS.UI.Controls;

partial class LichLamControl
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent()
    {
        lblTitle = new Label();
        pnlCard = new Panel();
        pnlTopWrapper = new TableLayoutPanel();
        pnlFilterRow = new FlowLayoutPanel();
        cboFilterNV = new ComboBox();
        txtFilterDate = new TextBox();
        btnFilter = new Button();
        btnClearFilter = new Button();
        txtSearch = new TextBox();
        pnlBtnRow = new FlowLayoutPanel();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDel = new Button();
        btnApprove = new Button();
        btnReject = new Button();
        gridData = new DataGridView();
        SuspendLayout();

        BackColor = Color.FromArgb(248, 250, 252);
        Padding = new Padding(20, 18, 20, 18);

        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTitle.Height = 38;
        lblTitle.UseMnemonic = false;
        lblTitle.Text = "Quản lý Lịch làm việc & Duyệt đổi ca";

        pnlCard.Dock = DockStyle.Fill;
        pnlCard.BackColor = Color.White;
        pnlCard.Padding = new Padding(14);

        pnlTopWrapper.Dock = DockStyle.Top;
        pnlTopWrapper.RowCount = 2;
        pnlTopWrapper.ColumnCount = 1;
        pnlTopWrapper.AutoSize = true;
        pnlTopWrapper.Padding = new Padding(0, 0, 0, 8);

        pnlFilterRow.AutoSize = true;
        cboFilterNV.DropDownStyle = ComboBoxStyle.DropDownList;
        cboFilterNV.Width = 175;
        txtFilterDate.Width = 105;
        txtFilterDate.PlaceholderText = "YYYY-MM-DD";
        btnFilter.Text = "Lọc lịch"; btnFilter.BackColor = Color.FromArgb(37, 99, 235); btnFilter.ForeColor = Color.White;
        btnClearFilter.Text = "Xem tất cả"; btnClearFilter.BackColor = Color.FromArgb(100, 116, 139); btnClearFilter.ForeColor = Color.White;
        txtSearch.Width = 150;

        pnlFilterRow.Controls.AddRange([
            new Label { Text = "Nhân viên:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) },
            cboFilterNV,
            new Label { Text = "Ngày:", AutoSize = true, Margin = new Padding(6, 6, 4, 0) },
            txtFilterDate,
            btnFilter,
            btnClearFilter,
            new Label { Text = "Tìm nhanh:", AutoSize = true, Margin = new Padding(8, 6, 4, 0) },
            txtSearch
        ]);

        pnlBtnRow.AutoSize = true;
        btnAdd.Text = "+ Thêm lịch"; btnAdd.BackColor = Color.FromArgb(37, 99, 235); btnAdd.ForeColor = Color.White;
        btnEdit.Text = "Sửa lịch"; btnEdit.BackColor = Color.FromArgb(22, 163, 74); btnEdit.ForeColor = Color.White;
        btnDel.Text = "Xóa lịch"; btnDel.BackColor = Color.FromArgb(220, 38, 38); btnDel.ForeColor = Color.White;
        btnApprove.Text = "Duyệt đổi ca"; btnApprove.BackColor = Color.FromArgb(14, 116, 144); btnApprove.ForeColor = Color.White;
        btnReject.Text = "Từ chối đổi ca"; btnReject.BackColor = Color.FromArgb(217, 119, 6); btnReject.ForeColor = Color.White;
        pnlBtnRow.Controls.AddRange([btnAdd, btnEdit, btnDel, btnApprove, btnReject]);

        pnlTopWrapper.Controls.Add(pnlFilterRow, 0, 0);
        pnlTopWrapper.Controls.Add(pnlBtnRow, 0, 1);

        gridData.Dock = DockStyle.Fill;
        pnlCard.Controls.Add(gridData);
        pnlCard.Controls.Add(pnlTopWrapper);

        Controls.Add(pnlCard);
        Controls.Add(lblTitle);
        Size = new Size(980, 660);
        ResumeLayout(false);
    }

    #endregion

    private Label lblTitle = null!;
    private Panel pnlCard = null!;
    private TableLayoutPanel pnlTopWrapper = null!;
    private FlowLayoutPanel pnlFilterRow = null!;
    private ComboBox cboFilterNV = null!;
    private TextBox txtFilterDate = null!;
    private Button btnFilter = null!;
    private Button btnClearFilter = null!;
    private TextBox txtSearch = null!;
    private FlowLayoutPanel pnlBtnRow = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnDel = null!;
    private Button btnApprove = null!;
    private Button btnReject = null!;
    private DataGridView gridData = null!;
}
