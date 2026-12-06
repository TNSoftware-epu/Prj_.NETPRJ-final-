namespace QuanLyStudioCS.UI;

public static class UiTheme
{
    public static readonly Color SidebarBg = Color.FromArgb(30, 41, 59);
    public static readonly Color SidebarActive = Color.FromArgb(37, 99, 235);
    public static readonly Color SidebarHover = Color.FromArgb(51, 65, 85);
    public static readonly Color ContentBg = Color.FromArgb(248, 250, 252);
    public static readonly Color CardBg = Color.White;
    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color Cyan = Color.FromArgb(14, 116, 144);
    public static readonly Color Success = Color.FromArgb(22, 163, 74);
    public static readonly Color Warning = Color.FromArgb(217, 119, 6);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color MutedText = Color.FromArgb(100, 116, 139);
    public static readonly Color BorderColor = Color.FromArgb(226, 232, 240);

    public static readonly Font FontTitle = new("Segoe UI", 15F, FontStyle.Bold);
    public static readonly Font FontSubtitle = new("Segoe UI", 10.5F, FontStyle.Bold);
    public static readonly Font FontRegular = new("Segoe UI", 9.5F, FontStyle.Regular);
    public static readonly Font FontBold = new("Segoe UI", 9.5F, FontStyle.Bold);
    public static readonly Font FontSmall = new("Segoe UI", 8.5F, FontStyle.Regular);

    public static Button CreateButton(string text, Color bg)
    {
        var btn = new Button
        {
            Text = text,
            BackColor = bg,
            ForeColor = Color.White,
            Font = FontBold
        };
        StyleButton(btn);
        return btn;
    }

    public static void StyleButton(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.AutoSize = true;
        btn.Padding = new Padding(10, 4, 10, 4);
        btn.Margin = new Padding(0, 2, 8, 2);
        btn.Cursor = Cursors.Hand;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.GridColor = BorderColor;
        grid.RowHeadersVisible = false;
        grid.RowTemplate.Height = 32;
        grid.Font = FontRegular;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeight = 36;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(15, 23, 42),
            Font = FontBold,
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Color.FromArgb(15, 23, 42),
            SelectionBackColor = Color.FromArgb(219, 234, 254),
            SelectionForeColor = Color.FromArgb(30, 58, 138),
            Padding = new Padding(4, 0, 4, 0)
        };
    }

    public static TableLayoutPanel CreateFormLayout(int rows)
    {
        var tbl = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = rows,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(18, 14, 18, 10)
        };
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int i = 0; i < rows; i++)
            tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        return tbl;
    }

    public static void AddFormRow(TableLayoutPanel tbl, int row, string label, Control control)
    {
        var lbl = new Label
        {
            Text = label,
            Font = FontBold,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 12, 6)
        };
        control.Font = FontRegular;
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = new Padding(0, 5, 0, 5);
        if (control is TextBox or ComboBox or NumericUpDown or DateTimePicker)
            control.MinimumSize = new Size(240, 28);

        tbl.Controls.Add(lbl, 0, row);
        tbl.Controls.Add(control, 1, row);
    }

    public static void AddDetailRow(TableLayoutPanel tbl, int row, string label, string? value)
    {
        var k = new Label
        {
            Text = label,
            Font = FontBold,
            ForeColor = MutedText,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 14, 6)
        };
        var v = new Label
        {
            Text = string.IsNullOrWhiteSpace(value) ? "(Chưa cập nhật)" : value,
            Font = FontRegular,
            AutoSize = true,
            MaximumSize = new Size(340, 0),
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 0, 6)
        };
        tbl.Controls.Add(k, 0, row);
        tbl.Controls.Add(v, 1, row);
    }

    public static Panel CreateDialogFooter(Form dlg, Button btnSave, string cancelText = "Hủy")
    {
        var footer = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            Dock = DockStyle.Bottom,
            AutoSize = true,
            BackColor = ContentBg,
            Padding = new Padding(12, 10, 14, 10)
        };
        var btnCancel = CreateButton(cancelText, MutedText);
        btnCancel.Click += (_, _) => dlg.DialogResult = DialogResult.Cancel;
        footer.Controls.Add(btnSave);
        footer.Controls.Add(btnCancel);
        dlg.CancelButton = btnCancel;
        return footer;
    }

    public static string NextCode(string prefix, IEnumerable<string?> existingIds)
    {
        int max = 0;
        string p = prefix.ToUpperInvariant();
        foreach (string? id in existingIds)
        {
            if (string.IsNullOrWhiteSpace(id)) continue;
            string s = id.Trim().ToUpperInvariant();
            if (s.StartsWith(p, StringComparison.Ordinal) && int.TryParse(s[p.Length..], out int num))
                max = Math.Max(max, num);
        }
        return $"{prefix}{max + 1:D2}";
    }
}
