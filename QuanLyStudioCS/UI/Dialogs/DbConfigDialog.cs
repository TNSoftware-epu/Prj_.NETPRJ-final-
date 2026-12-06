using QuanLyStudioCS.Database;

namespace QuanLyStudioCS.UI.Dialogs;

public sealed class DbConfigDialog : Form
{
    public DbConfigDialog()
    {
        Text = "Cấu hình kết nối Microsoft SQL Server";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        BackColor = Color.White;

        var txtHost = new TextBox { Text = DbConnection.Host };
        var txtPort = new TextBox { Text = DbConnection.Port };
        var txtDb = new TextBox { Text = DbConnection.DatabaseName };
        var txtUser = new TextBox { Text = DbConnection.User };
        var txtPass = new TextBox { Text = DbConnection.Password, UseSystemPasswordChar = true };

        var tbl = UiTheme.CreateFormLayout(5);
        UiTheme.AddFormRow(tbl, 0, "Máy chủ (Host):", txtHost);
        UiTheme.AddFormRow(tbl, 1, "Cổng (Port):", txtPort);
        UiTheme.AddFormRow(tbl, 2, "Tên CSDL:", txtDb);
        UiTheme.AddFormRow(tbl, 3, "Tài khoản SQL:", txtUser);
        UiTheme.AddFormRow(tbl, 4, "Mật khẩu SQL:", txtPass);

        var btnTest = UiTheme.CreateButton("Kiểm tra kết nối", UiTheme.Cyan);
        var btnSave = UiTheme.CreateButton("Lưu cấu hình", UiTheme.Primary);

        btnTest.Click += (_, _) =>
        {
            DbConnection.Configure(txtHost.Text, txtPort.Text, txtDb.Text, txtUser.Text, txtPass.Text);
            if (DbConnection.TestConnection())
                MessageBox.Show(this, "Kết nối SQL Server thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(this, "Không thể kết nối tới SQL Server. Vui lòng kiểm tra lại thông số hoặc dịch vụ SQL.", "Kết nối thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        };

        btnSave.Click += (_, _) =>
        {
            DbConnection.Configure(txtHost.Text, txtPort.Text, txtDb.Text, txtUser.Text, txtPass.Text);
            DialogResult = DialogResult.OK;
        };

        var footer = UiTheme.CreateDialogFooter(this, btnSave);
        footer.Controls.Add(btnTest);

        Controls.Add(tbl);
        Controls.Add(footer);
    }
}
