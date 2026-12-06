#nullable enable
namespace QuanLyStudioCS.UI.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlSidebar = new Panel();
        pnlNavList = new FlowLayoutPanel();
        pnlUserBox = new Panel();
        lblBrand = new Label();
        lblName = new Label();
        lblRole = new Label();
        pnlFooter = new Panel();
        btnLogout = new Button();
        pnlContent = new Panel();
        pnlSidebar.SuspendLayout();
        pnlUserBox.SuspendLayout();
        pnlFooter.SuspendLayout();
        SuspendLayout();

        // pnlSidebar
        pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Width = 264;
        pnlSidebar.Controls.Add(pnlNavList);
        pnlSidebar.Controls.Add(pnlFooter);
        pnlSidebar.Controls.Add(pnlUserBox);

        // pnlUserBox
        pnlUserBox.BackColor = Color.FromArgb(15, 23, 42);
        pnlUserBox.Dock = DockStyle.Top;
        pnlUserBox.Height = 98;
        pnlUserBox.Padding = new Padding(16, 14, 16, 10);
        pnlUserBox.Controls.Add(lblRole);
        pnlUserBox.Controls.Add(lblName);
        pnlUserBox.Controls.Add(lblBrand);

        lblBrand.Dock = DockStyle.Top;
        lblBrand.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblBrand.ForeColor = Color.White;
        lblBrand.Height = 26;
        lblBrand.Text = "AURA MEDIA STUDIO";

        lblName.Dock = DockStyle.Top;
        lblName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblName.ForeColor = Color.FromArgb(226, 232, 240);
        lblName.Height = 24;
        lblName.Text = "Quản trị viên";

        lblRole.Dock = DockStyle.Fill;
        lblRole.Font = new Font("Segoe UI", 8.5F);
        lblRole.ForeColor = Color.FromArgb(148, 163, 184);
        lblRole.Text = "Vai trò: QL Studio";

        // pnlNavList
        pnlNavList.Dock = DockStyle.Fill;
        pnlNavList.FlowDirection = FlowDirection.TopDown;
        pnlNavList.WrapContents = false;
        pnlNavList.Padding = new Padding(10, 14, 10, 10);

        // pnlFooter
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 58;
        pnlFooter.Padding = new Padding(12, 10, 12, 12);
        pnlFooter.Controls.Add(btnLogout);

        btnLogout.BackColor = Color.FromArgb(220, 38, 38);
        btnLogout.Dock = DockStyle.Fill;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLogout.ForeColor = Color.White;
        btnLogout.Text = "Đăng xuất";
        btnLogout.Click += BtnLogout_Click;

        // pnlContent
        pnlContent.BackColor = Color.FromArgb(248, 250, 252);
        pnlContent.Dock = DockStyle.Fill;

        // MainForm
        ClientSize = new Size(1260, 740);
        MinimumSize = new Size(1024, 640);
        Controls.Add(pnlContent);
        Controls.Add(pnlSidebar);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Hệ thống Quản lý Studio chụp ảnh — Aura Media Studio";
        pnlSidebar.ResumeLayout(false);
        pnlUserBox.ResumeLayout(false);
        pnlFooter.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlSidebar = null!;
    private FlowLayoutPanel pnlNavList = null!;
    private Panel pnlUserBox = null!;
    private Label lblBrand = null!;
    private Label lblName = null!;
    private Label lblRole = null!;
    private Panel pnlFooter = null!;
    private Button btnLogout = null!;
    private Panel pnlContent = null!;
}
