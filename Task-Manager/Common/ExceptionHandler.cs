using Microsoft.Extensions.Logging;

namespace Task_Manager.Common;

public class ExceptionHandler
{
    private readonly ILogger<ExceptionHandler> _logger;

    public ExceptionHandler(ILogger<ExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async Task ShowException(Exception ex)
    {
        _logger.LogError(ex, ex.Message);

        await Shell.Current.DisplayAlertAsync(
            "Błąd",
            ex.Message,
            "OK");
    }
}