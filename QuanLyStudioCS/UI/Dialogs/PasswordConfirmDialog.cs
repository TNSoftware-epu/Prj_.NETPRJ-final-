using QuanLyStudioCS.Utils;

namespace QuanLyStudioCS.UI.Dialogs;

public sealed class PasswordConfirmDialog : Form
{
    private readonly TextBox _txtPass = new() { UseSystemPasswordChar = true };

    private PasswordConfirmDialog(string actionSummary)
    {
        Text = "Xác thực mật khẩu Quản trị (QL Studio)";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        BackColor = Color.White;

        var tbl = UiTheme.CreateFormLayout(2);
        var lblDesc = new Label
        {
            Text = $"{actionSummary}\nVui lòng nhập lại mật khẩu tài khoản đang đăng nhập để xác nhận:",
            Font = UiTheme.FontRegular,
            AutoSize = true,
            MaximumSize = new Size(380, 0),
            Margin = new Padding(0, 4, 0, 8)
        };
        tbl.Controls.Add(lblDesc, 0, 0);
        tbl.SetColumnSpan(lblDesc, 2);
        UiTheme.AddFormRow(tbl, 1, "Mật khẩu xác thực:", _txtPass);

        var btnConfirm = UiTheme.CreateButton("Xác nhận xóa", UiTheme.Danger);
        btnConfirm.Click += (_, _) =>
        {
            if (SessionManager.VerifyCurrentPassword(_txtPass.Text))
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show(this, "Mật khẩu xác thực không chính xác!", "Xác thực thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        AcceptButton = btnConfirm;
        Controls.Add(tbl);
        Controls.Add(UiTheme.CreateDialogFooter(this, btnConfirm));
    }

    public static bool Confirm(IWin32Window owner, string actionSummary)
    {
        using var dlg = new PasswordConfirmDialog(actionSummary);
        return dlg.ShowDialog(owner) == DialogResult.OK;
    }
}
