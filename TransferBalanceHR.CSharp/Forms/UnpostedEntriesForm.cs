using System.Data;

namespace TransferBalanceHR.Forms;

public sealed class UnpostedEntriesForm : Form
{
    public bool CancelRequested { get; private set; } = true;

    public UnpostedEntriesForm(string title, string message, DataTable data)
    {
        Text = title;
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        Size = new Size(860, 520);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Tahoma", 8.25f, FontStyle.Regular);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var lbl = new Label
        {
            Text = message,
            Dock = DockStyle.Top,
            Height = 55,
            Padding = new Padding(12),
            ForeColor = Color.DarkRed,
            Font = new Font("Tahoma", 9f, FontStyle.Bold)
        };

        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            DataSource = data,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };

        var pnlBottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 46,
            BackColor = Color.FromArgb(240, 242, 245)
        };

        var btnCancel = new Button
        {
            Text = "إلغاء العملية",
            Location = new Point(15, 8),
            Size = new Size(130, 30),
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold),
            BackColor = Color.FromArgb(220, 53, 69),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            DialogResult = DialogResult.Cancel
        };
        btnCancel.Click += (_, _) =>
        {
            CancelRequested = true;
            Close();
        };

        var btnClose = new Button
        {
            Text = "إغلاق النافذة",
            Location = new Point(155, 8),
            Size = new Size(110, 30),
            Font = new Font("Tahoma", 8.25f, FontStyle.Regular),
            FlatStyle = FlatStyle.System,
            Cursor = Cursors.Hand,
            DialogResult = DialogResult.OK
        };
        btnClose.Click += (_, _) =>
        {
            CancelRequested = true;
            Close();
        };

        pnlBottom.Controls.AddRange(new Control[] { btnCancel, btnClose });

        Controls.Add(grid);
        Controls.Add(lbl);
        Controls.Add(pnlBottom);

        CancelButton = btnCancel;
        AcceptButton = btnCancel;
    }
}
