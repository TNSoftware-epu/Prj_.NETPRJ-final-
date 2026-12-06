#nullable enable
namespace QuanLyStudioCS.UI.Controls;

partial class TaiKhoanControl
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
        tabControl = new TabControl();
        tabAccounts = new TabPage();
        pnlTkTop = new TableLayoutPanel();
        pnlTkSearch = new FlowLayoutPanel();
        lblSearch = new Label();
        txtSearch = new TextBox();
        pnlTkButtons = new FlowLayoutPanel();
        btnAdd = new Button();
        btnEdit = new Button();
        btnRole = new Button();
        btnToggle = new Button();
        btnReset = new Button();
        btnRefresh = new Button();
        gridTaiKhoan = new DataGridView();
        tabLogs = new TabPage();
        pnlLogTop = new FlowLayoutPanel();
        lblLogSearch = new Label();
        txtLogSearch = new TextBox();
        btnLogRefresh = new Button();
        gridLog = new DataGridView();
        SuspendLayout();

        BackColor = Color.FromArgb(248, 250, 252);
        Padding = new Padding(20, 18, 20, 18);

        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTitle.Height = 38;
        lblTitle.UseMnemonic = false;
        lblTitle.Text = "Quản lý Tài khoản nhân viên & Phân quyền";

        tabControl.Dock = DockStyle.Fill;
        tabControl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        tabControl.Controls.Add(tabAccounts);
        tabControl.Controls.Add(tabLogs);

        // tabAccounts
        tabAccounts.BackColor = Color.White;
        tabAccounts.Padding = new Padding(12);
        tabAccounts.Text = "Danh sách Tài khoản";

        pnlTkTop.Dock = DockStyle.Top;
        pnlTkTop.RowCount = 2;
        pnlTkTop.ColumnCount = 1;
        pnlTkTop.AutoSize = true;
        pnlTkTop.Padding = new Padding(0, 0, 0, 8);

        pnlTkSearch.AutoSize = true;
        lblSearch.AutoSize = true;
        lblSearch.Text = "Tìm kiếm:";
        lblSearch.Margin = new Padding(0, 6, 6, 0);
        txtSearch.Width = 260;
        txtSearch.Font = new Font("Segoe UI", 9.5F);
        pnlTkSearch.Controls.Add(lblSearch);
        pnlTkSearch.Controls.Add(txtSearch);

        pnlTkButtons.AutoSize = true;
        btnAdd.Text = "+ Tạo tài khoản"; btnAdd.BackColor = Color.FromArgb(37, 99, 235); btnAdd.ForeColor = Color.White;
        btnEdit.Text = "Cập nhật TK"; btnEdit.BackColor = Color.FromArgb(14, 116, 144); btnEdit.ForeColor = Color.White;
        btnRole.Text = "Phân quyền"; btnRole.BackColor = Color.FromArgb(22, 163, 74); btnRole.ForeColor = Color.White;
        btnToggle.Text = "Khóa / Mở khóa"; btnToggle.BackColor = Color.FromArgb(217, 119, 6); btnToggle.ForeColor = Color.White;
        btnReset.Text = "Đặt lại MK"; btnReset.BackColor = Color.FromArgb(220, 38, 38); btnReset.ForeColor = Color.White;
        btnRefresh.Text = "Tải lại"; btnRefresh.BackColor = Color.FromArgb(100, 116, 139); btnRefresh.ForeColor = Color.White;
        pnlTkButtons.Controls.AddRange([btnAdd, btnEdit, btnRole, btnToggle, btnReset, btnRefresh]);

        pnlTkTop.Controls.Add(pnlTkSearch, 0, 0);
        pnlTkTop.Controls.Add(pnlTkButtons, 0, 1);

        gridTaiKhoan.Dock = DockStyle.Fill;
        tabAccounts.Controls.Add(gridTaiKhoan);
        tabAccounts.Controls.Add(pnlTkTop);

        // tabLogs
        tabLogs.BackColor = Color.White;
        tabLogs.Padding = new Padding(12);
        tabLogs.Text = "Nhật ký hoạt động (Audit Log)";

        pnlLogTop.Dock = DockStyle.Top;
        pnlLogTop.AutoSize = true;
        pnlLogTop.Padding = new Padding(0, 0, 0, 8);
        lblLogSearch.AutoSize = true;
        lblLogSearch.Text = "Lọc nhật ký:";
        lblLogSearch.Margin = new Padding(0, 6, 6, 0);
        txtLogSearch.Width = 280;
        txtLogSearch.Font = new Font("Segoe UI", 9.5F);
        btnLogRefresh.Text = "Làm mới nhật ký"; btnLogRefresh.BackColor = Color.FromArgb(37, 99, 235); btnLogRefresh.ForeColor = Color.White;
        pnlLogTop.Controls.AddRange([lblLogSearch, txtLogSearch, btnLogRefresh]);

        gridLog.Dock = DockStyle.Fill;
        tabLogs.Controls.Add(gridLog);
        tabLogs.Controls.Add(pnlLogTop);

        Controls.Add(tabControl);
        Controls.Add(lblTitle);
        Size = new Size(980, 660);
        ResumeLayout(false);
    }

    #endregion

    private Label lblTitle = null!;
    private TabControl tabControl = null!;
    private TabPage tabAccounts = null!;
    private TableLayoutPanel pnlTkTop = null!;
    private FlowLayoutPanel pnlTkSearch = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private FlowLayoutPanel pnlTkButtons = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnRole = null!;
    private Button btnToggle = null!;
    private Button btnReset = null!;
    private Button btnRefresh = null!;
    private DataGridView gridTaiKhoan = null!;
    private TabPage tabLogs = null!;
    private FlowLayoutPanel pnlLogTop = null!;
    private Label lblLogSearch = null!;
    private TextBox txtLogSearch = null!;
    private Button btnLogRefresh = null!;
    private DataGridView gridLog = null!;
}
