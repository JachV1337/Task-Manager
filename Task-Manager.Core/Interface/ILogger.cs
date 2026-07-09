public interface ILogger
{
    void LogInformation(string message);

    void LogWarning(string message);

    void LogError(string message);

    void LogError(Exception exception, string message);

    void LogCritical(string message);
}