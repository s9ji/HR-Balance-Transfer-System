using TransferBalanceHR.Forms;

namespace TransferBalanceHR;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.DpiUnawareGdiScaled);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Application.ThreadException += (_, e) =>
        {
            MessageBox.Show(
                $"حدث خطأ غير معالج في الواجهة:\n{e.Exception.Message}",
                "خطأ في التطبيق",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
            {
                MessageBox.Show(
                    $"حدث خطأ حرج في التطبيق:\n{ex.Message}",
                    "خطأ حرج",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        };

        Application.Run(new MainForm());
    }
}
