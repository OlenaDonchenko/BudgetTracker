namespace BudgetTracker.Services;

using BudgetTracker.Events;

public class LoggerService
{
    private readonly string _logFilePath;

    public LoggerService(TransactionService transactionService)
    {
        Directory.CreateDirectory("logs");

        _logFilePath = Path.Combine("logs", "transactions.log");

        transactionService.TransactionAdded += OnTransactionAdded;
    }

    private void OnTransactionAdded(
        object? sender,
        TransactionAddedEventArgs e)
    {
        string logMessage =
            $"{e.Transaction.Timestamp:yyyy-MM-dd HH:mm:ss} | " +
            $"{e.Transaction.Type} | " +
            $"{e.Transaction.Description} | " +
            $"{e.Transaction.Amount}\n";

        File.AppendAllText(_logFilePath, logMessage);
    }
}