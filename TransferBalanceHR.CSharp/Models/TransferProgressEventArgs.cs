namespace TransferBalanceHR.Models;

public enum LogLevel
{
    Info = 0,
    Success = 1,
    Warning = 2,
    Error = 3
}

public sealed class TransferProgressEventArgs : EventArgs
{
    public int Percentage { get; init; }
    public string StageTitle { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public LogLevel Level { get; init; } = LogLevel.Info;
    public DateTime Timestamp { get; init; } = DateTime.Now;
}
