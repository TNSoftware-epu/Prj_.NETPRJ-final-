using QuanLyStudioCS.Database;
using QuanLyStudioCS.Repositories;
using QuanLyStudioCS.UI.Dialogs;
using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.UI.Forms;

public partial class LoginForm : Form
{
    private readonly TaiKhoanRepository _taiKhoanRepo = new();

    public LoginForm()
    {
        InitializeComponent();
        UiTheme.StyleButton(btnLogin);
        UiTheme.StyleButton(btnDbConfig);
        chkDemoMode.Checked = DbConnection.IsDemoMode;
    }

    private void BtnDbConfig_Click(object? sender, EventArgs e)
    {
        using var dlg = new DbConfigDialog();
        dlg.ShowDialog(this);
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        DbConnection.IsDemoMode = chkDemoMode.Checked;
        if (!DbConnection.IsDemoMode && !DbConnection.TestConnection())
        {
            var pick = MessageBox.Show(
                this,
                $"Không thể kết nối Microsoft SQL Server ({DbConnection.Host}:{DbConnection.Port}).\nBạn có muốn chuyển sang Chế độ Demo (Dữ liệu mẫu) để tiếp tục sử dụng không?",
                "Chế độ Demo Fallback",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (pick != DialogResult.Yes)
                return;

            DbConnection.IsDemoMode = true;
            chkDemoMode.Checked = true;
        }

        try
        {
            var tk = _taiKhoanRepo.DangNhap(txtUsername.Text, txtPassword.Text);
            if (tk is null)
            {
                MessageBox.Show(this, "Tên đăng nhập hoặc mật khẩu không chính xác!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SessionManager.Login(tk);
            Hide();
            var main = new MainForm();
            main.FormClosed += (_, _) =>
            {
                if (!SessionManager.IsLoggedIn)
                {
                    txtPassword.Clear();
                    Show();
                }
                else
                {
                    Close();
                }
            };
            main.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
