namespace TransferBalanceHR.Models;

/// <summary>
/// استثناء مخصص يحمل رسالة واضحة بالعربية مع المرحلة التي حدث فيها الخطأ والتفاصيل التقنية.
/// </summary>
public sealed class TransferException : Exception
{
    public string StageName { get; }
    public string TechnicalDetails { get; }

    public TransferException(string stageName, string userFriendlyMessage, Exception? innerException = null)
        : base(userFriendlyMessage, innerException)
    {
        StageName = stageName;
        TechnicalDetails = innerException?.ToString() ?? string.Empty;
    }

    public string FormatFullArabicReport()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"المرحلة: {StageName}");
        sb.AppendLine($"الرسالة التوضيحية: {Message}");
        if (InnerException != null)
        {
            sb.AppendLine($"سبب الخطأ من النظام/السيرفر: {InnerException.Message}");
            if (InnerException.InnerException != null)
            {
                sb.AppendLine($"تفاصيل إضافية: {InnerException.InnerException.Message}");
            }
        }
        return sb.ToString();
    }
}
