using System.Data;

namespace TransferBalanceHR.Forms;

public partial class UnpostedEntriesForm : Form
{
    public bool CancelRequested { get; private set; } = true;

    public UnpostedEntriesForm(string title, string message, DataTable data)
    {
        InitializeComponent();

        Text = title;
        _lbl.Text = message;
        _grid.DataSource = data;

        _btnCancel.Click += (_, _) =>
        {
            CancelRequested = true;
            Close();
        };

        _btnClose.Click += (_, _) =>
        {
            CancelRequested = true;
            Close();
        };
    }
}
