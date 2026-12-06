#nullable enable
namespace QuanLyStudioCS.UI.Controls;

partial class NhanVienControl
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
        pnlStats = new TableLayoutPanel();
        lblStatTongNV = new Label();
        lblStatDangLam = new Label();
        lblStatNgayCong = new Label();
        lblStatBienBan = new Label();
        lblStatBoiThuong = new Label();
        tabControl = new TabControl();
        tabNV = new TabPage();
        pnlNvTop = new TableLayoutPanel();
        pnlNvSearch = new FlowLayoutPanel();
        txtNvSearch = new TextBox();
        pnlNvBtns = new FlowLayoutPanel();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDel = new Button();
        btnCsv = new Button();
        btnReload = new Button();
        gridNV = new DataGridView();
        tabBB = new TabPage();
        pnlBbTop = new FlowLayoutPanel();
        txtBbSearch = new TextBox();
        btnAddBB = new Button();
        btnDelBB = new Button();
        gridBB = new DataGridView();
        SuspendLayout();

        BackColor = Color.FromArgb(248, 250, 252);
        Padding = new Padding(20, 18, 20, 18);

        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTitle.Height = 36;
        lblTitle.UseMnemonic = false;
        lblTitle.Text = "Quản lý Nhân viên, Biên bản sự vụ & Thống kê";

        pnlStats.Dock = DockStyle.Top;
        pnlStats.Height = 68;
        pnlStats.ColumnCount = 5;
        pnlStats.RowCount = 1;
        pnlStats.Padding = new Padding(0, 0, 0, 10);
        for (int i = 0; i < 5; i++)
            pnlStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));

        pnlStats.Controls.Add(BuildStatCard("Tổng nhân viên", lblStatTongNV, Color.FromArgb(37, 99, 235)), 0, 0);
        pnlStats.Controls.Add(BuildStatCard("Đang làm việc", lblStatDangLam, Color.FromArgb(22, 163, 74)), 1, 0);
        pnlStats.Controls.Add(BuildStatCard("Tổng ngày công", lblStatNgayCong, Color.FromArgb(14, 116, 144)), 2, 0);
        pnlStats.Controls.Add(BuildStatCard("Số biên bản", lblStatBienBan, Color.FromArgb(217, 119, 6)), 3, 0);
        pnlStats.Controls.Add(BuildStatCard("Tổng bồi thường", lblStatBoiThuong, Color.FromArgb(220, 38, 38)), 4, 0);

        tabControl.Dock = DockStyle.Fill;
        tabControl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        tabControl.Controls.Add(tabNV);
        tabControl.Controls.Add(tabBB);

        // tabNV
        tabNV.BackColor = Color.White;
        tabNV.Padding = new Padding(12);
        tabNV.Text = "Hồ sơ Nhân viên";

        pnlNvTop.Dock = DockStyle.Top;
        pnlNvTop.RowCount = 2;
        pnlNvTop.ColumnCount = 1;
        pnlNvTop.AutoSize = true;
        pnlNvTop.Padding = new Padding(0, 0, 0, 8);

        pnlNvSearch.AutoSize = true;
        pnlNvSearch.Controls.Add(new Label { Text = "Tìm kiếm:", AutoSize = true, Margin = new Padding(0, 6, 6, 0) });
        txtNvSearch.Width = 260;
        txtNvSearch.Font = new Font("Segoe UI", 9.5F);
        pnlNvSearch.Controls.Add(txtNvSearch);

        pnlNvBtns.AutoSize = true;
        btnAdd.Text = "+ Thêm NV"; btnAdd.BackColor = Color.FromArgb(37, 99, 235); btnAdd.ForeColor = Color.White;
        btnEdit.Text = "Sửa NV"; btnEdit.BackColor = Color.FromArgb(22, 163, 74); btnEdit.ForeColor = Color.White;
        btnDel.Text = "Xóa NV"; btnDel.BackColor = Color.FromArgb(220, 38, 38); btnDel.ForeColor = Color.White;
        btnCsv.Text = "Xuất CSV"; btnCsv.BackColor = Color.FromArgb(14, 116, 144); btnCsv.ForeColor = Color.White;
        btnReload.Text = "Tải lại"; btnReload.BackColor = Color.FromArgb(100, 116, 139); btnReload.ForeColor = Color.White;
        pnlNvBtns.Controls.AddRange([btnAdd, btnEdit, btnDel, btnCsv, btnReload]);

        pnlNvTop.Controls.Add(pnlNvSearch, 0, 0);
        pnlNvTop.Controls.Add(pnlNvBtns, 0, 1);

        gridNV.Dock = DockStyle.Fill;
        tabNV.Controls.Add(gridNV);
        tabNV.Controls.Add(pnlNvTop);

        // tabBB
        tabBB.BackColor = Color.White;
        tabBB.Padding = new Padding(12);
        tabBB.Text = "Biên bản sự vụ";

        pnlBbTop.Dock = DockStyle.Top;
        pnlBbTop.AutoSize = true;
        pnlBbTop.Padding = new Padding(0, 0, 0, 8);
        txtBbSearch.Width = 240;
        txtBbSearch.Font = new Font("Segoe UI", 9.5F);
        btnAddBB.Text = "+ Lập biên bản"; btnAddBB.BackColor = Color.FromArgb(37, 99, 235); btnAddBB.ForeColor = Color.White;
        btnDelBB.Text = "Xóa biên bản"; btnDelBB.BackColor = Color.FromArgb(220, 38, 38); btnDelBB.ForeColor = Color.White;
        pnlBbTop.Controls.AddRange([new Label { Text = "Tìm biên bản:", AutoSize = true, Margin = new Padding(0, 6, 6, 0) }, txtBbSearch, btnAddBB, btnDelBB]);

        gridBB.Dock = DockStyle.Fill;
        tabBB.Controls.Add(gridBB);
        tabBB.Controls.Add(pnlBbTop);

        Controls.Add(tabControl);
        Controls.Add(pnlStats);
        Controls.Add(lblTitle);
        Size = new Size(980, 660);
        ResumeLayout(false);
    }

    private static Panel BuildStatCard(string title, Label valLbl, Color accent)
    {
        var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 8, 0), Padding = new Padding(10, 6, 10, 6) };
        var bar = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = accent };
        var t = new Label { Text = title, Dock = DockStyle.Top, Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(100, 116, 139), Height = 18 };
        valLbl.Dock = DockStyle.Fill;
        valLbl.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        valLbl.Text = "0";
        card.Controls.Add(valLbl);
        card.Controls.Add(t);
        card.Controls.Add(bar);
        return card;
    }

    #endregion

    private Label lblTitle = null!;
    private TableLayoutPanel pnlStats = null!;
    private Label lblStatTongNV = null!;
    private Label lblStatDangLam = null!;
    private Label lblStatNgayCong = null!;
    private Label lblStatBienBan = null!;
    private Label lblStatBoiThuong = null!;
    private TabControl tabControl = null!;
    private TabPage tabNV = null!;
    private TableLayoutPanel pnlNvTop = null!;
    private FlowLayoutPanel pnlNvSearch = null!;
    private TextBox txtNvSearch = null!;
    private FlowLayoutPanel pnlNvBtns = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnDel = null!;
    private Button btnCsv = null!;
    private Button btnReload = null!;
    private DataGridView gridNV = null!;
    private TabPage tabBB = null!;
    private FlowLayoutPanel pnlBbTop = null!;
    private TextBox txtBbSearch = null!;
    private Button btnAddBB = null!;
    private Button btnDelBB = null!;
    private DataGridView gridBB = null!;
}
