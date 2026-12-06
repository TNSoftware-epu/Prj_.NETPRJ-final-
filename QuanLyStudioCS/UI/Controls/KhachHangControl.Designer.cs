#nullable enable
namespace QuanLyStudioCS.UI.Controls;

partial class KhachHangControl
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
        pnlTop = new TableLayoutPanel();
        pnlSearch = new FlowLayoutPanel();
        txtSearch = new TextBox();
        pnlButtons = new FlowLayoutPanel();
        btnAdd = new Button();
        btnDetail = new Button();
        btnEdit = new Button();
        btnDel = new Button();
        btnReload = new Button();
        gridData = new DataGridView();
        SuspendLayout();

        BackColor = Color.FromArgb(248, 250, 252);
        Padding = new Padding(20, 18, 20, 18);

        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTitle.Height = 38;
        lblTitle.Text = "Quản lý Khách hàng";

        pnlCard.Dock = DockStyle.Fill;
        pnlCard.BackColor = Color.White;
        pnlCard.Padding = new Padding(14);

        pnlTop.Dock = DockStyle.Top;
        pnlTop.RowCount = 2;
        pnlTop.ColumnCount = 1;
        pnlTop.AutoSize = true;
        pnlTop.Padding = new Padding(0, 0, 0, 8);

        pnlSearch.AutoSize = true;
        pnlSearch.Controls.Add(new Label { Text = "Tìm theo tên / SĐT:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), AutoSize = true, Margin = new Padding(0, 6, 6, 0) });
        txtSearch.Width = 280;
        txtSearch.Font = new Font("Segoe UI", 9.5F);
        pnlSearch.Controls.Add(txtSearch);

        pnlButtons.AutoSize = true;
        btnAdd.Text = "+ Thêm khách hàng"; btnAdd.BackColor = Color.FromArgb(37, 99, 235); btnAdd.ForeColor = Color.White;
        btnDetail.Text = "Xem chi tiết"; btnDetail.BackColor = Color.FromArgb(14, 116, 144); btnDetail.ForeColor = Color.White;
        btnEdit.Text = "Sửa thông tin"; btnEdit.BackColor = Color.FromArgb(22, 163, 74); btnEdit.ForeColor = Color.White;
        btnDel.Text = "Xóa khách hàng"; btnDel.BackColor = Color.FromArgb(220, 38, 38); btnDel.ForeColor = Color.White;
        btnReload.Text = "Tải lại"; btnReload.BackColor = Color.FromArgb(100, 116, 139); btnReload.ForeColor = Color.White;
        pnlButtons.Controls.AddRange([btnAdd, btnDetail, btnEdit, btnDel, btnReload]);

        pnlTop.Controls.Add(pnlSearch, 0, 0);
        pnlTop.Controls.Add(pnlButtons, 0, 1);

        gridData.Dock = DockStyle.Fill;
        pnlCard.Controls.Add(gridData);
        pnlCard.Controls.Add(pnlTop);

        Controls.Add(pnlCard);
        Controls.Add(lblTitle);
        Size = new Size(980, 660);
        ResumeLayout(false);
    }

    #endregion

    private Label lblTitle = null!;
    private Panel pnlCard = null!;
    private TableLayoutPanel pnlTop = null!;
    private FlowLayoutPanel pnlSearch = null!;
    private TextBox txtSearch = null!;
    private FlowLayoutPanel pnlButtons = null!;
    private Button btnAdd = null!;
    private Button btnDetail = null!;
    private Button btnEdit = null!;
    private Button btnDel = null!;
    private Button btnReload = null!;
    private DataGridView gridData = null!;
}
