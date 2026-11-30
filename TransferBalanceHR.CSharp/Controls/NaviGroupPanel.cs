using System.Drawing.Drawing2D;

namespace TransferBalanceHR.Controls;

/// <summary>
/// حاوية تحاكي مظهر Guifreaks.NavigationBar.NaviGroup (Office2007Black) بدقة وأناقة عالية. 
/// </summary>
public sealed class NaviGroupPanel : Panel
{
    public const int HeaderHeight = 26;
    private string _headerText = string.Empty;

    public string HeaderText
    {
        get => _headerText;
        set
        {
            _headerText = value ?? string.Empty;
            Invalidate();
        }
    }

    public NaviGroupPanel()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        BackColor = Color.White;
        Padding = new Padding(6, HeaderHeight + 6, 6, 6);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var headerRect = new Rectangle(0, 0, Width, HeaderHeight);

        // تدرج Office 2007 Black الأنيق
        using (var brush = new LinearGradientBrush(
            headerRect,
            Color.FromArgb(78, 80, 84),
            Color.FromArgb(32, 34, 38),
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(brush, headerRect);
        }

        // خط إضاءة خفيف أعلى الهيدر (Glossy effect)
        using (var lightPen = new Pen(Color.FromArgb(125, 128, 134)))
        {
            g.DrawLine(lightPen, 1, 1, Width - 2, 1);
        }

        // حدود الإطار الخارجي وفاصل الهيدر
        using (var borderPen = new Pen(Color.FromArgb(145, 150, 158)))
        {
            g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
            g.DrawLine(borderPen, 0, HeaderHeight, Width, HeaderHeight);
        }

        // نص عنوان الهيدر
        if (!string.IsNullOrEmpty(_headerText))
        {
            var textRect = new Rectangle(8, 0, Width - 16, HeaderHeight);
            TextRenderer.DrawText(
                g,
                _headerText,
                new Font("Tahoma", 9f, FontStyle.Bold),
                textRect,
                Color.White,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
