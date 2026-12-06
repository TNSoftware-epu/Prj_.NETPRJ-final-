#nullable enable
namespace QuanLyStudioCS.UI.Forms;

partial class LoginForm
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
        pnlBanner = new Panel();
        lblBrand = new Label();
        lblSub = new Label();
        pnlForm = new Panel();
        lblUser = new Label();
        txtUsername = new TextBox();
        lblPass = new Label();
        txtPassword = new TextBox();
        chkDemoMode = new CheckBox();
        lblHint = new Label();
        pnlActions = new FlowLayoutPanel();
        btnLogin = new Button();
        btnDbConfig = new Button();
        pnlBanner.SuspendLayout();
        pnlForm.SuspendLayout();
        pnlActions.SuspendLayout();
        SuspendLayout();

        // pnlBanner
        pnlBanner.BackColor = Color.FromArgb(30, 41, 59);
        pnlBanner.Dock = DockStyle.Top;
        pnlBanner.Height = 86;
        pnlBanner.Controls.Add(lblSub);
        pnlBanner.Controls.Add(lblBrand);

        // lblBrand
        lblBrand.Dock = DockStyle.Top;
        lblBrand.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblBrand.ForeColor = Color.White;
        lblBrand.Height = 48;
        lblBrand.Text = "AURA MEDIA STUDIO";
        lblBrand.TextAlign = ContentAlignment.BottomCenter;

        // lblSub
        lblSub.Dock = DockStyle.Fill;
        lblSub.Font = new Font("Segoe UI", 9F);
        lblSub.ForeColor = Color.FromArgb(148, 163, 184);
        lblSub.Text = "Phần mềm Quản lý Studio chụp ảnh (C# .NET 8 + SQL Server)";
        lblSub.TextAlign = ContentAlignment.TopCenter;

        // pnlForm
        pnlForm.BackColor = Color.White;
        pnlForm.Dock = DockStyle.Fill;
        pnlForm.Controls.Add(lblHint);
        pnlForm.Controls.Add(chkDemoMode);
        pnlForm.Controls.Add(txtPassword);
        pnlForm.Controls.Add(lblPass);
        pnlForm.Controls.Add(txtUsername);
        pnlForm.Controls.Add(lblUser);

        lblUser.AutoSize = true;
        lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUser.Location = new Point(32, 20);
        lblUser.Text = "Tên đăng nhập:";

        txtUsername.Font = new Font("Segoe UI", 10F);
        txtUsername.Location = new Point(32, 44);
        txtUsername.Size = new Size(446, 29);
        txtUsername.Text = "ql_studio";

        lblPass.AutoSize = true;
        lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPass.Location = new Point(32, 84);
        lblPass.Text = "Mật khẩu:";

        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(32, 108);
        txtPassword.Size = new Size(446, 29);
        txtPassword.UseSystemPasswordChar = true;

        chkDemoMode.AutoSize = true;
        chkDemoMode.Font = new Font("Segoe UI", 9F);
        chkDemoMode.ForeColor = Color.FromArgb(100, 116, 139);
        chkDemoMode.Location = new Point(32, 150);
        chkDemoMode.Text = "Chạy chế độ Demo (Dữ liệu mẫu, không cần SQL Server)";

        lblHint.AutoSize = true;
        lblHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
        lblHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblHint.Location = new Point(32, 182);
        lblHint.Text = "Tài khoản mẫu: ql_studio / tv_minhanh / photo_duy / kt_linh (MK: Studio@123)";

        // pnlActions
        pnlActions.BackColor = Color.FromArgb(248, 250, 252);
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.FlowDirection = FlowDirection.RightToLeft;
        pnlActions.Height = 58;
        pnlActions.Padding = new Padding(12, 10, 24, 10);
        pnlActions.Controls.Add(btnLogin);
        pnlActions.Controls.Add(btnDbConfig);

        btnLogin.BackColor = Color.FromArgb(37, 99, 235);
        btnLogin.ForeColor = Color.White;
        btnLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLogin.Text = "Đăng nhập";
        btnLogin.Click += BtnLogin_Click;

        btnDbConfig.BackColor = Color.FromArgb(100, 116, 139);
        btnDbConfig.ForeColor = Color.White;
        btnDbConfig.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDbConfig.Text = "Cấu hình DB";
        btnDbConfig.Click += BtnDbConfig_Click;

        // LoginForm
        AcceptButton = btnLogin;
        ClientSize = new Size(510, 365);
        Controls.Add(pnlForm);
        Controls.Add(pnlActions);
        Controls.Add(pnlBanner);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập — Hệ thống Quản lý Studio (Aura Media Studio)";
        pnlBanner.ResumeLayout(false);
        pnlForm.ResumeLayout(false);
        pnlForm.PerformLayout();
        pnlActions.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlBanner = null!;
    private Label lblBrand = null!;
    private Label lblSub = null!;
    private Panel pnlForm = null!;
    private Label lblUser = null!;
    private TextBox txtUsername = null!;
    private Label lblPass = null!;
    private TextBox txtPassword = null!;
    private CheckBox chkDemoMode = null!;
    private Label lblHint = null!;
    private FlowLayoutPanel pnlActions = null!;
    private Button btnLogin = null!;
    private Button btnDbConfig = null!;
}
